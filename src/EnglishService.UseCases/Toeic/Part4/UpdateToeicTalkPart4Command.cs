using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part4;

public record UpdateToeicTalkPart4Command(
    int Id,
    string? AudioUrl,
    string TalkText,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<QuestionPart4Input> Questions
) : ICommand<Result>;

public class UpdateToeicTalkPart4Handler(
    IRepository<ToeicTalkPart4> _repository
) : ICommandHandler<UpdateToeicTalkPart4Command, Result>
{
    public async ValueTask<Result> Handle(UpdateToeicTalkPart4Command command, CancellationToken ct)
    {
        var talkId = ToeicTalkPart4Id.From(command.Id);
        var talk = await _repository.FirstOrDefaultAsync(
            new GetToeicTalkPart4ByIdSpec(talkId), ct);

        if (talk is null)
            return Result.NotFound();

        var questions = command.Questions.ToList();
        if (questions.Count != 3)
            return Result.Invalid(new ValidationError("A talk must have exactly 3 questions."));

        foreach (var q in questions)
        {
            var answers = q.Answers.ToList();
            if (answers.Count != 4)
                return Result.Invalid(new ValidationError($"Question {q.OrderIndex} must have exactly 4 answers."));
            if (answers.Count(a => a.IsCorrect) != 1)
                return Result.Invalid(new ValidationError($"Question {q.OrderIndex} must have exactly 1 correct answer."));
        }

        talk.Update(command.AudioUrl, command.TalkText, command.Explanation);

        talk.Questions.Clear();
        foreach (var q in questions)
        {
            var question = new ToeicQuestionPart4(talk.Id, q.OrderIndex, q.QuestionText, q.Explanation);
            foreach (var a in q.Answers)
                question.Answers.Add(new ToeicPart4Answer(question.Id, a.Text, a.IsCorrect));
            talk.Questions.Add(question);
        }

        talk.ToeicPart4Tags.Clear();
        foreach (var tagId in command.TagIds.Distinct())
            talk.ToeicPart4Tags.Add(new ToeicPart4Tag(talk.Id, TagId.From(tagId)));

        talk.KnowledgeLinks.Clear();
        foreach (var knowledgeTopicId in command.KnowledgeTopicIds.Distinct())
            talk.KnowledgeLinks.Add(new ToeicPart4Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.UpdateAsync(talk, ct);
        return Result.Success();
    }
}
