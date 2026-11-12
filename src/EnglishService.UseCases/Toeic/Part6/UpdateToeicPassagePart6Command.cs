using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part6;

public record UpdateToeicPassagePart6Command(
    int Id,
    string? PassageTitle,
    string PassageText,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<QuestionPart6Input> Questions
) : ICommand<Result>;

public class UpdateToeicPassagePart6Handler(
    IRepository<ToeicPassagePart6> _repository
) : ICommandHandler<UpdateToeicPassagePart6Command, Result>
{
    public async ValueTask<Result> Handle(UpdateToeicPassagePart6Command command, CancellationToken ct)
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

        var passageId = ToeicPassagePart6Id.From(command.Id);
        var passage = await _repository.FirstOrDefaultAsync(
            new GetToeicPassagePart6ByIdSpec(passageId), ct);

        if (passage is null)
            return Result.NotFound();

        passage.Update(command.PassageTitle, command.PassageText, command.Explanation);

        passage.Questions.Clear();
        foreach (var q in command.Questions)
        {
            var question = new ToeicQuestionPart6(passage.Id, q.OrderIndex, q.Explanation);
            foreach (var a in q.Answers)
                question.Answers.Add(new ToeicPart6Answer(question.Id, a.Text, a.IsCorrect));
            passage.Questions.Add(question);
        }

        passage.ToeicPart6Tags.Clear();
        foreach (var tagId in command.TagIds.Distinct())
            passage.ToeicPart6Tags.Add(new ToeicPart6Tag(passage.Id, TagId.From(tagId)));

        passage.KnowledgeLinks.Clear();
        foreach (var knowledgeTopicId in command.KnowledgeTopicIds.Distinct())
            passage.KnowledgeLinks.Add(new ToeicPart6Knowledge(passage.Id, KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.UpdateAsync(passage, ct);
        return Result.Success();
    }
}
