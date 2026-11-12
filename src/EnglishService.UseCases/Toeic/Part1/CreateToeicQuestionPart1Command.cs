using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part1;

public record CreateToeicPart1AnswerInput(string Text, bool IsCorrect);

public record CreateToeicQuestionPart1Command(
    string ImageUrl,
    string? AudioUrl,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    List<CreateToeicPart1AnswerInput> Answers
) : ICommand<Result<ToeicQuestionPart1Id>>;

public class CreateToeicQuestionPart1Handler(
    IRepository<ToeicQuestionPart1> _questionRepo,
    IReadRepository<Tag> _tagRepo,
    IReadRepository<KnowledgeTopic> _knowledgeTopicRepo
) : ICommandHandler<CreateToeicQuestionPart1Command, Result<ToeicQuestionPart1Id>>
{
    public async ValueTask<Result<ToeicQuestionPart1Id>> Handle(
        CreateToeicQuestionPart1Command command,
        CancellationToken ct)
    {
        var answers = command.Answers.ToList();
        if (answers.Count != 4 || answers.Count(a => a.IsCorrect) != 1)
            return Result.Invalid(new ValidationError("Must have exactly 4 answers with exactly 1 correct"));

        var tagIds = command.TagIds.Distinct().ToArray();
        foreach (var tagId in tagIds)
        {
            var tag = await _tagRepo.GetByIdAsync(TagId.From(tagId), ct);
            if (tag is null)
                return Result.Invalid(new ValidationError($"Tag not found: {tagId}"));
        }

        var knowledgeTopicIds = command.KnowledgeTopicIds.Distinct().ToArray();
        foreach (var knowledgeTopicId in knowledgeTopicIds)
        {
            var topic = await _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(knowledgeTopicId), ct);
            if (topic is null)
                return Result.Invalid(new ValidationError($"KnowledgeTopic not found: {knowledgeTopicId}"));
        }

        var entity = new ToeicQuestionPart1(command.ImageUrl, command.AudioUrl, command.Explanation);

        foreach (var input in answers)
            entity.Answers.Add(new ToeicPart1Answer(entity.Id, input.Text, input.IsCorrect));

        foreach (var tagId in tagIds)
            entity.ToeicQuestionPart1Tags.Add(new ToeicQuestionPart1Tag(TagId.From(tagId)));

        foreach (var knowledgeTopicId in knowledgeTopicIds)
            entity.KnowledgeLinks.Add(new ToeicPart1Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        await _questionRepo.AddAsync(entity, ct);
        return entity.Id;
    }
}
