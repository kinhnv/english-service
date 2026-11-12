using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part3;

public record CreateToeicPart3AnswerInput(string Text, bool IsCorrect);

public record CreateToeicPart3QuestionInput(string QuestionText, string? Explanation, List<CreateToeicPart3AnswerInput> Answers);

public record CreateToeicConversationPart3Command(
    string? AudioUrl,
    string ConversationText,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    List<CreateToeicPart3QuestionInput> Questions
) : ICommand<Result<ToeicConversationPart3Id>>;

public class CreateToeicConversationPart3Handler(
    IRepository<ToeicConversationPart3> _repo,
    IReadRepository<Tag> _tagRepo,
    IReadRepository<KnowledgeTopic> _knowledgeTopicRepo
) : ICommandHandler<CreateToeicConversationPart3Command, Result<ToeicConversationPart3Id>>
{
    public async ValueTask<Result<ToeicConversationPart3Id>> Handle(
        CreateToeicConversationPart3Command command,
        CancellationToken ct)
    {
        if (command.Questions.Count == 0)
            return Result.Invalid(new ValidationError("Must have at least 1 question"));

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

        var entity = new ToeicConversationPart3(command.AudioUrl, command.ConversationText, command.Explanation);

        var index = 0;
        foreach (var questionInput in command.Questions)
        {
            var answers = questionInput.Answers.ToList();
            if (answers.Count != 4 || answers.Count(a => a.IsCorrect) != 1)
                return Result.Invalid(new ValidationError("Each question must have exactly 4 answers with exactly 1 correct"));

            var question = new ToeicQuestionPart3(entity.Id, index, questionInput.QuestionText, questionInput.Explanation);
            foreach (var answerInput in answers)
                question.Answers.Add(new ToeicPart3Answer(question.Id, answerInput.Text, answerInput.IsCorrect));
            entity.Questions.Add(question);
            index++;
        }

        foreach (var tagId in tagIds)
            entity.ToeicPart3Tags.Add(new ToeicPart3Tag(entity.Id, TagId.From(tagId)));

        foreach (var knowledgeTopicId in knowledgeTopicIds)
            entity.KnowledgeLinks.Add(new ToeicPart3Knowledge(entity.Id, KnowledgeTopicId.From(knowledgeTopicId)));

        await _repo.AddAsync(entity, ct);
        return entity.Id;
    }
}
