using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part5;

public record UpdateToeicQuestionPart5Command(
    int Id,
    string Text,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<AnswerInput> Answers
) : ICommand<Result>;

public class UpdateToeicQuestionPart5Handler(IRepository<ToeicQuestionPart5> _repository)
    : ICommandHandler<UpdateToeicQuestionPart5Command, Result>
{
    public async ValueTask<Result> Handle(UpdateToeicQuestionPart5Command command, CancellationToken ct)
    {
        var answers = command.Answers.ToList();
        if (answers.Count != 4 || answers.Count(a => a.IsCorrect) != 1)
            return Result.Invalid(new ValidationError("Must have exactly 4 answers with exactly 1 correct"));

        var questionId = ToeicQuestionPart5Id.From(command.Id);
        var question = await _repository.FirstOrDefaultAsync(
            new GetToeicQuestionPart5ByIdSpec(questionId), ct);

        if (question is null)
            return Result.NotFound();

        question.Update(command.Text, command.Explanation);
        // In place: answer ids are referenced by quiz history.
        ChildSync.Sync(question.Answers, a => a.Id.IsInitialized() ? a.Id.Value : int.MaxValue, answers,
            (a, _) => new ToeicAnswer(question.Id, a.Text, a.IsCorrect),
            (e, a, _) => e.Update(a.Text, a.IsCorrect));

        question.RecomputeIdempotencyKey(answers.Select(a => a.Text));

        question.ToeicQuestionPart5Tags.Clear();
        var tagIds = command.TagIds.Distinct().ToArray();
        foreach (var tagId in tagIds)
            question.ToeicQuestionPart5Tags.Add(new ToeicQuestionPart5Tag(question.Id, TagId.From(tagId)));

        question.KnowledgeLinks.Clear();
        foreach (var knowledgeTopicId in command.KnowledgeTopicIds.Distinct())
            question.KnowledgeLinks.Add(new ToeicQuestionPart5Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.UpdateAsync(question, ct);
        return Result.Success();
    }
}
