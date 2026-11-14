using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part3;

public record UpdateToeicConversationPart3Command(
    int Id,
    string? AudioUrl,
    string ConversationText,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    List<CreateToeicPart3QuestionInput> Questions
) : ICommand<Result>;

public class UpdateToeicConversationPart3Handler(
    IRepository<ToeicConversationPart3> _repo,
    IReadRepository<Tag> _tagRepo,
    IReadRepository<KnowledgeTopic> _knowledgeTopicRepo,
    IToeicHistory _history
) : ICommandHandler<UpdateToeicConversationPart3Command, Result>
{
    public async ValueTask<Result> Handle(UpdateToeicConversationPart3Command command, CancellationToken ct)
    {
        if (command.Questions.Count == 0)
            return Result.Invalid(new ValidationError("Must have at least 1 question"));

        var entity = await _repo.FirstOrDefaultAsync(
            new GetToeicConversationPart3ByIdSpec(ToeicConversationPart3Id.From(command.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        entity.Update(command.AudioUrl, command.ConversationText, command.Explanation);

        var tagIds = command.TagIds.Distinct().ToArray();
        foreach (var tagId in tagIds)
        {
            var tag = await _tagRepo.GetByIdAsync(TagId.From(tagId), ct);
            if (tag is null)
                return Result.Invalid(new ValidationError($"Tag not found: {tagId}"));
        }

        var knowledgeTopicIds = command.KnowledgeTopicIds.Distinct().ToArray();
        foreach (var knowledgeTopicId in knowledgeTopicIds)
        {
            var topic = await _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(knowledgeTopicId), ct);
            if (topic is null)
                return Result.Invalid(new ValidationError($"KnowledgeTopic not found: {knowledgeTopicId}"));
        }

        if (command.Questions.Any(q => q.Answers.Count != 4 || q.Answers.Count(a => a.IsCorrect) != 1))
            return Result.Invalid(new ValidationError("Each question must have exactly 4 answers with exactly 1 correct"));

        // In place (by position): question and answer ids are referenced by quiz history and scores.
        var removed = ChildSync.Sync(entity.Questions, q => q.OrderIndex, command.Questions,
            (q, i) =>
            {
                var question = new ToeicQuestionPart3(entity.Id, i, q.QuestionText, q.Explanation);
                foreach (var a in q.Answers)
                    question.Answers.Add(new ToeicPart3Answer(question.Id, a.Text, a.IsCorrect));
                return question;
            },
            (question, q, i) =>
            {
                question.Update(i, q.QuestionText, q.Explanation);
                ChildSync.Sync(question.Answers, a => a.Id.IsInitialized() ? a.Id.Value : int.MaxValue, q.Answers,
                    (a, _) => new ToeicPart3Answer(question.Id, a.Text, a.IsCorrect),
                    (e, a, _) => e.Update(a.Text, a.IsCorrect));
            });
        var removedIds = removed.Select(q => q.Id).ToList();
        if (removedIds.Count > 0 && await _history.AnyAnswerAsync<Part3QuizSessionAnswer>(a => removedIds.Contains(a.ToeicQuestionPart3Id), ct))
            return Result.Conflict(ToeicHistoryErrors.InUse);

        entity.ToeicPart3Tags.Clear();
        foreach (var tagId in tagIds)
            entity.ToeicPart3Tags.Add(new ToeicPart3Tag(entity.Id, TagId.From(tagId)));

        entity.KnowledgeLinks.Clear();
        foreach (var knowledgeTopicId in knowledgeTopicIds)
            entity.KnowledgeLinks.Add(new ToeicPart3Knowledge(entity.Id, KnowledgeTopicId.From(knowledgeTopicId)));

        await _repo.UpdateAsync(entity, ct);
        return Result.Success();
    }
}
