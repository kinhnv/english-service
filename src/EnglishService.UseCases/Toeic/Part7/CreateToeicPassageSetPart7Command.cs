using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part7;

public record AnswerPart7Input(string Text, bool IsCorrect);

public record QuestionPart7Input(
    int OrderIndex,
    string QuestionText,
    string? Explanation,
    IEnumerable<AnswerPart7Input> Answers
);

public record PassagePart7Input(
    int OrderIndex,
    string PassageType,
    string? PassageTitle,
    string PassageText
);

public record CreateToeicPassageSetPart7Command(
    IEnumerable<PassagePart7Input> Passages,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<QuestionPart7Input> Questions
) : ICommand<Result<ToeicPassageSetPart7Id>>;

public class CreateToeicPassageSetPart7Handler(
    IRepository<ToeicPassageSetPart7> _repository,
    IReadRepository<KnowledgeTopic> _knowledgeTopicRepo
) : ICommandHandler<CreateToeicPassageSetPart7Command, Result<ToeicPassageSetPart7Id>>
{
    public async ValueTask<Result<ToeicPassageSetPart7Id>> Handle(
        CreateToeicPassageSetPart7Command command,
        CancellationToken ct)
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

        var set = new ToeicPassageSetPart7(passageCount, command.Explanation);

        var knowledgeTopicIds = command.KnowledgeTopicIds.Distinct().ToArray();
        foreach (var knowledgeTopicId in knowledgeTopicIds)
        {
            var topic = await _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(knowledgeTopicId), ct);
            if (topic is null)
                return Result.Invalid(new ValidationError($"KnowledgeTopic not found: {knowledgeTopicId}"));
        }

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

        foreach (var q in questions)
        {
            var question = new ToeicQuestionPart7(set.Id, q.OrderIndex, q.QuestionText, q.Explanation);
            foreach (var a in q.Answers)
                question.Answers.Add(new ToeicPart7Answer(question.Id, a.Text, a.IsCorrect));
            set.Questions.Add(question);
        }

        foreach (var tagId in command.TagIds.Distinct())
            set.ToeicPart7Tags.Add(new ToeicPart7Tag(set.Id, TagId.From(tagId)));

        foreach (var knowledgeTopicId in knowledgeTopicIds)
            set.KnowledgeLinks.Add(new ToeicPart7Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.AddAsync(set, ct);
        return set.Id;
    }
}
