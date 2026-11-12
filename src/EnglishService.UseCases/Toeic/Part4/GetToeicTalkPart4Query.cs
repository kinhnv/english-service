using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part4;

public record ToeicTalkPart4DetailDto(int Id, string? AudioUrl, string TalkText, string? Explanation, IEnumerable<QuestionTagRefDto> Tags, IEnumerable<ToeicQuestionPart4WithAnswersDto> Questions, IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics);

public record GetToeicTalkPart4Query(int Id) : IQuery<Result<ToeicTalkPart4DetailDto>>;

public class GetToeicTalkPart4Handler(IReadRepository<ToeicTalkPart4> _repository)
  : IQueryHandler<GetToeicTalkPart4Query, Result<ToeicTalkPart4DetailDto>>
{
    public async ValueTask<Result<ToeicTalkPart4DetailDto>> Handle(GetToeicTalkPart4Query query, CancellationToken ct)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicTalkPart4ByIdSpec(ToeicTalkPart4Id.From(query.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        var dto = new ToeicTalkPart4DetailDto(
            entity.Id.Value,
            entity.AudioUrl,
            entity.TalkText,
            entity.Explanation,
            entity.ToeicPart4Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)),
            entity.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionPart4WithAnswersDto(
                q.Id.Value, q.OrderIndex, q.QuestionText, q.Explanation,
                q.Answers.Select(a => new ToeicPart4AnswerDto(a.Id.Value, a.Text, a.IsCorrect))
            )),
            entity.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)));

        return Result.Success(dto);
    }
}
