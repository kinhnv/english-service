using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part3;

public record ToeicConversationPart3DetailDto(
    int Id,
    string? AudioUrl,
    string ConversationText,
    string? Explanation,
    IEnumerable<QuestionTagRefDto> Tags,
    IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics,
    IEnumerable<ToeicPart3QuestionDto> Questions);

public record ToeicPart3QuestionDto(
    int Id,
    int OrderIndex,
    string QuestionText,
    string? Explanation,
    IEnumerable<ToeicPart3AnswerDto> Answers);

public record ToeicPart3AnswerDto(int Id, string Text, bool IsCorrect);

public record GetToeicConversationPart3Query(int Id) : IQuery<Result<ToeicConversationPart3DetailDto>>;

public class GetToeicConversationPart3Handler(IReadRepository<ToeicConversationPart3> _repository)
    : IQueryHandler<GetToeicConversationPart3Query, Result<ToeicConversationPart3DetailDto>>
{
    public async ValueTask<Result<ToeicConversationPart3DetailDto>> Handle(
        GetToeicConversationPart3Query query, CancellationToken ct)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicConversationPart3ByIdSpec(ToeicConversationPart3Id.From(query.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        var dto = new ToeicConversationPart3DetailDto(
            entity.Id.Value,
            entity.AudioUrl,
            entity.ConversationText,
            entity.Explanation,
            entity.ToeicPart3Tags.Select(t => new QuestionTagRefDto(t.Tag!.Id.Value, t.Tag!.Name)),
            entity.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)),
            entity.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicPart3QuestionDto(
                q.Id.Value, q.OrderIndex, q.QuestionText, q.Explanation,
                q.Answers.Select(a => new ToeicPart3AnswerDto(a.Id.Value, a.Text, a.IsCorrect))
            ))
        );

        return Result.Success(dto);
    }
}
