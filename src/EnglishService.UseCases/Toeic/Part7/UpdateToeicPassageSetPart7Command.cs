using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part7;

public record UpdateToeicPassageSetPart7Command(
    int Id,
    IEnumerable<PassagePart7Input> Passages,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<QuestionPart7Input> Questions
) : ICommand<Result>;

public class UpdateToeicPassageSetPart7Handler(
    IRepository<ToeicPassageSetPart7> _repository
) : ICommandHandler<UpdateToeicPassageSetPart7Command, Result>
{
    public async ValueTask<Result> Handle(UpdateToeicPassageSetPart7Command command, CancellationToken ct)
    {
        var passages = command.Passages.ToList();
        var questions = command.Questions.ToList();

        var passageCount = passages.Count;
        if (passageCount is 1)
        {
            if (questions.Count is not (2 or 3 or 4))
                return Result.Invalid(new ValidationError("PassageCount=1 requires 2, 3, or 4 questions."));
        }
        else if (passageCount is 2 or 3)
        {
            if (questions.Count != 5)
                return Result.Invalid(new ValidationError("PassageCount=2 or 3 requires exactly 5 questions."));
        }
        else
        {
            return Result.Invalid(new ValidationError("PassageCount must be 1, 2, or 3."));
        }

        var set = await _repository.FirstOrDefaultAsync(
            new GetToeicPassageSetPart7ByIdSpec(ToeicPassageSetPart7Id.From(command.Id)), ct);

        if (set is null)
            return Result.NotFound();

        set.Update(passageCount, command.Explanation);

        set.Passages.Clear();
        foreach (var p in passages)
        {
            PassagePart7Type passageType;
            if (PassagePart7Type.TryFromName(p.PassageType, true, out var pt))
                passageType = pt;
            else if (int.TryParse(p.PassageType, out var pv) && PassagePart7Type.TryFromValue(pv, out var ptv))
                passageType = ptv;
            else
                return Result.Invalid(new ValidationError($"Unrecognized PassageType: {p.PassageType}"));

            set.Passages.Add(new ToeicPassagePart7(set.Id, p.OrderIndex, passageType, p.PassageTitle, p.PassageText));
        }

        set.RecomputeIdempotencyKey();

        set.Questions.Clear();
        foreach (var q in questions)
        {
            var question = new ToeicQuestionPart7(set.Id, q.OrderIndex, q.QuestionText, q.Explanation);
            foreach (var a in q.Answers)
                question.Answers.Add(new ToeicPart7Answer(question.Id, a.Text, a.IsCorrect));
            set.Questions.Add(question);
        }

        set.ToeicPart7Tags.Clear();
        foreach (var tagId in command.TagIds.Distinct())
            set.ToeicPart7Tags.Add(new ToeicPart7Tag(set.Id, TagId.From(tagId)));

        set.KnowledgeLinks.Clear();
        foreach (var knowledgeTopicId in command.KnowledgeTopicIds.Distinct())
            set.KnowledgeLinks.Add(new ToeicPart7Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.UpdateAsync(set, ct);
        return Result.Success();
    }
}
