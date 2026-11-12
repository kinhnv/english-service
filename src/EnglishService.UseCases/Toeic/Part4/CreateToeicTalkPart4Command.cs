using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part4;

public record AnswerPart4Input(string Text, bool IsCorrect);

public record QuestionPart4Input(int OrderIndex, string QuestionText, string? Explanation, IEnumerable<AnswerPart4Input> Answers);

public record CreateToeicTalkPart4Command(
    string? AudioUrl,
    string TalkText,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<QuestionPart4Input> Questions
) : ICommand<Result<ToeicTalkPart4Id>>;

public class CreateToeicTalkPart4Handler(
    IRepository<ToeicTalkPart4> _repository,
    IReadRepository<KnowledgeTopic> _knowledgeTopicRepo
) : ICommandHandler<CreateToeicTalkPart4Command, Result<ToeicTalkPart4Id>>
{
    public async ValueTask<Result<ToeicTalkPart4Id>> Handle(
        CreateToeicTalkPart4Command command,
        CancellationToken ct)
    {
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

        var talk = new ToeicTalkPart4(command.AudioUrl, command.TalkText, command.Explanation);

        foreach (var q in questions)
        {
            var question = new ToeicQuestionPart4(talk.Id, q.OrderIndex, q.QuestionText, q.Explanation);
            foreach (var a in q.Answers)
                question.Answers.Add(new ToeicPart4Answer(question.Id, a.Text, a.IsCorrect));
            talk.Questions.Add(question);
        }

        var tagIds = command.TagIds.Distinct().ToArray();
        foreach (var tagId in tagIds)
            talk.ToeicPart4Tags.Add(new ToeicPart4Tag(talk.Id, TagId.From(tagId)));

        var knowledgeTopicIds = command.KnowledgeTopicIds.Distinct().ToArray();
        foreach (var knowledgeTopicId in knowledgeTopicIds)
        {
            var topic = await _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(knowledgeTopicId), ct);
            if (topic is null)
                return Result.Invalid(new ValidationError($"KnowledgeTopic not found: {knowledgeTopicId}"));
        }

        foreach (var knowledgeTopicId in knowledgeTopicIds)
            talk.KnowledgeLinks.Add(new ToeicPart4Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        await _repository.AddAsync(talk, ct);
        return talk.Id;
    }
}
