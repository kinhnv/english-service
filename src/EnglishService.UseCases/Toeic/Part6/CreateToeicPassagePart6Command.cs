using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part6;

public record AnswerPart6Input(string Text, bool IsCorrect);

public record QuestionPart6Input(int OrderIndex, string? Explanation, IEnumerable<AnswerPart6Input> Answers);

public record CreateToeicPassagePart6Command(
    string? PassageTitle,
    string PassageText,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<QuestionPart6Input> Questions
) : ICommand<Result<ToeicPassagePart6Id>>;

public class CreateToeicPassagePart6Handler(
    IRepository<ToeicPassagePart6> _repository,
    IReadRepository<KnowledgeTopic> _knowledgeTopicRepo
) : ICommandHandler<CreateToeicPassagePart6Command, Result<ToeicPassagePart6Id>>
{
    public async ValueTask<Result<ToeicPassagePart6Id>> Handle(
        CreateToeicPassagePart6Command command,
        CancellationToken ct)
    {
        var blankCount = 0;
        var idx = 0;
        while ((idx = command.PassageText.IndexOf("_____", idx, StringComparison.Ordinal)) != -1)
        {
            blankCount++;
            idx += 5;
        }
        if (blankCount != 4)
            return Result.Invalid(new ValidationError("Passage text must contain exactly 4 \"_____\" placeholders."));

        var knowledgeTopicIds = command.KnowledgeTopicIds.Distinct().ToArray();
        foreach (var knowledgeTopicId in knowledgeTopicIds)
        {
            var topic = await _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(knowledgeTopicId), ct);
            if (topic is null)
                return Result.Invalid(new ValidationError($"KnowledgeTopic not found: {knowledgeTopicId}"));
        }

        var passage = new ToeicPassagePart6(command.PassageTitle, command.PassageText, command.Explanation);

        foreach (var q in command.Questions)
        {
            var question = new ToeicQuestionPart6(passage.Id, q.OrderIndex, q.Explanation);
            foreach (var a in q.Answers)
                question.Answers.Add(new ToeicPart6Answer(question.Id, a.Text, a.IsCorrect));
            passage.Questions.Add(question);
        }

        foreach (var tagId in command.TagIds.Distinct())
            passage.ToeicPart6Tags.Add(new ToeicPart6Tag(passage.Id, TagId.From(tagId)));

        foreach (var knowledgeTopicId in knowledgeTopicIds)
            passage.KnowledgeLinks.Add(new ToeicPart6Knowledge(passage.Id, KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.AddAsync(passage, ct);
        return passage.Id;
    }
}
