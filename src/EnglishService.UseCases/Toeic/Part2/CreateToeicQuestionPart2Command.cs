using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part2;

public record CreateToeicPart2AnswerDto(string Text, bool IsCorrect);

public record CreateToeicQuestionPart2Command(
    string? AudioUrl,
    string QuestionText,
    string? Explanation,
    IEnumerable<int> TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<CreateToeicPart2AnswerDto> Answers
) : ICommand<Result<ToeicQuestionPart2Id>>;

public class CreateToeicQuestionPart2Handler(
    IRepository<ToeicQuestionPart2> _questionRepo,
    IReadRepository<Tag> _tagRepo,
    IReadRepository<KnowledgeTopic> _knowledgeTopicRepo
) : ICommandHandler<CreateToeicQuestionPart2Command, Result<ToeicQuestionPart2Id>>
{
    public async ValueTask<Result<ToeicQuestionPart2Id>> Handle(
        CreateToeicQuestionPart2Command command,
        CancellationToken ct)
    {
        var answers = command.Answers.ToList();
        if (answers.Count != 3 || answers.Count(a => a.IsCorrect) != 1)
            return Result.Invalid(new ValidationError("Must have exactly 3 answers with exactly 1 correct"));

        var tagIds = command.TagIds.Distinct().ToArray();
        foreach (var tagId in tagIds)
        {
            var tag = await _tagRepo.GetByIdAsync(TagId.From(tagId), ct);
            if (tag is null)
                return Result.Invalid(new ValidationError($"Tag not found: {tagId}"));
        }

        var entity = new ToeicQuestionPart2(command.AudioUrl, command.QuestionText, command.Explanation);

        foreach (var input in answers)
            entity.Answers.Add(new ToeicPart2Answer(entity.Id, input.Text, input.IsCorrect));

        entity.RecomputeIdempotencyKey();

        foreach (var tagId in tagIds)
            entity.ToeicQuestionPart2Tags.Add(new ToeicQuestionPart2Tag(TagId.From(tagId)));

        foreach (var knowledgeTopicId in command.KnowledgeTopicIds.Distinct())
        {
            var topic = await _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(knowledgeTopicId), ct);
            if (topic is null)
                return Result.Invalid(new ValidationError($"KnowledgeTopic not found: {knowledgeTopicId}"));

            entity.KnowledgeLinks.Add(new ToeicPart2Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));
        }

        await _questionRepo.AddAsync(entity, ct);
        return entity.Id;
    }
}
