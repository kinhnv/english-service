using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part1;

public record UpdateToeicQuestionPart1Command(
    int Id,
    string ImageUrl,
    string? AudioUrl,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    List<CreateToeicPart1AnswerInput> Answers
) : ICommand<Result>;

public class UpdateToeicQuestionPart1Handler(IRepository<ToeicQuestionPart1> _repository)
    : ICommandHandler<UpdateToeicQuestionPart1Command, Result>
{
    public async ValueTask<Result> Handle(UpdateToeicQuestionPart1Command command, CancellationToken ct)
    {
        var answers = command.Answers.ToList();
        if (answers.Count != 4 || answers.Count(a => a.IsCorrect) != 1)
            return Result.Invalid(new ValidationError("Must have exactly 4 answers with exactly 1 correct"));

        var questionId = ToeicQuestionPart1Id.From(command.Id);
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicQuestionPart1ByIdSpec(questionId), ct);

        if (entity is null)
            return Result.NotFound();

        entity.Update(command.ImageUrl, command.AudioUrl, command.Explanation);
        // In place: answer ids are referenced by quiz history.
        ChildSync.Sync(entity.Answers, a => a.Id.IsInitialized() ? a.Id.Value : int.MaxValue, answers,
            (a, _) => new ToeicPart1Answer(entity.Id, a.Text, a.IsCorrect),
            (e, a, _) => e.Update(a.Text, a.IsCorrect));

        entity.ToeicQuestionPart1Tags.Clear();
        var tagIds = command.TagIds.Distinct().ToArray();
        foreach (var tagId in tagIds)
            entity.ToeicQuestionPart1Tags.Add(new ToeicQuestionPart1Tag(TagId.From(tagId)));

        entity.KnowledgeLinks.Clear();
        foreach (var knowledgeTopicId in command.KnowledgeTopicIds.Distinct())
            entity.KnowledgeLinks.Add(new ToeicPart1Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.UpdateAsync(entity, ct);
        return Result.Success();
    }
}
