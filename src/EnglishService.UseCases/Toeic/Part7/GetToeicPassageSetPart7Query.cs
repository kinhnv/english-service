using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part7;

public record ToeicPassageSetPart7DetailDto(
    int Id,
    int PassageCount,
    string? Explanation,
    IEnumerable<QuestionTagRefDto> Tags,
    IEnumerable<ToeicPassagePart7Dto> Passages,
    IEnumerable<ToeicQuestionPart7WithAnswersDto> Questions,
    IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics);

public record GetToeicPassageSetPart7Query(int Id) : IQuery<Result<ToeicPassageSetPart7DetailDto>>;

public class GetToeicPassageSetPart7Handler(IReadRepository<ToeicPassageSetPart7> _repository)
  : IQueryHandler<GetToeicPassageSetPart7Query, Result<ToeicPassageSetPart7DetailDto>>
{
    public async ValueTask<Result<ToeicPassageSetPart7DetailDto>> Handle(GetToeicPassageSetPart7Query query, CancellationToken ct)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicPassageSetPart7ByIdSpec(ToeicPassageSetPart7Id.From(query.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        var dto = new ToeicPassageSetPart7DetailDto(
            entity.Id.Value,
            entity.PassageCount,
            entity.Explanation,
            entity.ToeicPart7Tags.Select(t => new QuestionTagRefDto(t.Tag!.Id.Value, t.Tag!.Name)),
            entity.Passages.OrderBy(p => p.OrderIndex).Select(p => new ToeicPassagePart7Dto(
                p.Id.Value, p.OrderIndex, p.PassageType.Name, p.PassageTitle, p.PassageText)),
            entity.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionPart7WithAnswersDto(
                q.Id.Value, q.OrderIndex, q.QuestionText, q.Explanation,
                q.Answers.Select(a => new ToeicPart7AnswerDto(a.Id.Value, a.Text, a.IsCorrect)))),
            entity.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))
        );

        return Result.Success(dto);
    }
}
