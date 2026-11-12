using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UseCases.Toeic.Part5;

public record AnswerInput(string Text, bool IsCorrect);

public record CreateToeicQuestionPart5Command(
    string Text,
    string? Explanation,
    int[] TagIds,
    int[] KnowledgeTopicIds,
    IEnumerable<AnswerInput> Answers
) : ICommand<Result<ToeicQuestionPart5Id>>;

public class CreateToeicQuestionPart5Handler(
    IRepository<ToeicQuestionPart5> _repository,
    IRepository<ToeicAnswer> _answerRepo,
    IRepository<ToeicQuestionPart5Tag> _tagAssocRepo,
    IRepository<Tag> _tagRepo,
    IReadRepository<KnowledgeTopic> _knowledgeTopicRepo
) : ICommandHandler<CreateToeicQuestionPart5Command, Result<ToeicQuestionPart5Id>>
{
    public async ValueTask<Result<ToeicQuestionPart5Id>> Handle(
        CreateToeicQuestionPart5Command command,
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

        var created = await _repository.AddAsync(new ToeicQuestionPart5(command.Text, command.Explanation), ct);

        foreach (var answer in answers)
            await _answerRepo.AddAsync(new ToeicAnswer(created.Id, answer.Text, answer.IsCorrect), ct);

        foreach (var tagId in tagIds)
            await _tagAssocRepo.AddAsync(new ToeicQuestionPart5Tag(created.Id, TagId.From(tagId)), ct);

        foreach (var knowledgeTopicId in knowledgeTopicIds)
            created.KnowledgeLinks.Add(new ToeicQuestionPart5Knowledge(KnowledgeTopicId.From(knowledgeTopicId)));

        created.RecomputeIdempotencyKey(answers.Select(a => a.Text));
        await _repository.UpdateAsync(created, ct);

        return created.Id;
    }
}
