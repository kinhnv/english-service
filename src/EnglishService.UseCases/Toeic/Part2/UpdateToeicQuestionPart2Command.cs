using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part2;

public record UpdateToeicPart2AnswerDto(int? Id, string Text, bool IsCorrect);

public record UpdateToeicQuestionPart2Command(
    int Id,
    string? AudioUrl,
    string QuestionText,
    string? Explanation,
    IEnumerable<int> TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<UpdateToeicPart2AnswerDto> Answers
) : ICommand<Result>;

public class UpdateToeicQuestionPart2Handler(IRepository<ToeicQuestionPart2> _repository)
    : ICommandHandler<UpdateToeicQuestionPart2Command, Result>
{
    public async ValueTask<Result> Handle(UpdateToeicQuestionPart2Command command, CancellationToken ct)
    {
        var answers = command.Answers.ToList();
        if (answers.Count != 3 || answers.Count(a => a.IsCorrect) != 1)
            return Result.Invalid(new ValidationError("Must have exactly 3 answers with exactly 1 correct"));

        var questionId = ToeicQuestionPart2Id.From(command.Id);
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicQuestionPart2ByIdWithAnswersAndTagsSpec(questionId), ct);

        if (entity is null)
            return Result.NotFound();

        entity.Update(command.AudioUrl, command.QuestionText, command.Explanation);
        // In place: answer ids are referenced by quiz history.
        ChildSync.Sync(entity.Answers, a => a.Id.IsInitialized() ? a.Id.Value : int.MaxValue, answers,
            (a, _) => new ToeicPart2Answer(entity.Id, a.Text, a.IsCorrect),
            (e, a, _) => e.Update(a.Text, a.IsCorrect));

        entity.RecomputeIdempotencyKey();

        entity.ToeicQuestionPart2Tags.Clear();
        var tagIds = command.TagIds.Distinct().ToArray();
        foreach (var tagId in tagIds)
            entity.ToeicQuestionPart2Tags.Add(new ToeicQuestionPart2Tag(TagId.From(tagId)));

        entity.KnowledgeLinks.Clear();
        foreach (var knowledgeTopicId in command.KnowledgeTopicIds.Distinct())
            entity.KnowledgeLinks.Add(new ToeicPart2Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.UpdateAsync(entity, ct);
        return Result.Success();
    }
}
