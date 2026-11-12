using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part6;

public record GetToeicPassagePart6Query(int Id) : IQuery<Result<ToeicPassagePart6DetailDto>>;

public class GetToeicPassagePart6Handler(IReadRepository<ToeicPassagePart6> _repository)
  : IQueryHandler<GetToeicPassagePart6Query, Result<ToeicPassagePart6DetailDto>>
{
    public async ValueTask<Result<ToeicPassagePart6DetailDto>> Handle(GetToeicPassagePart6Query query, CancellationToken ct)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicPassagePart6ByIdSpec(ToeicPassagePart6Id.From(query.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        var dto = new ToeicPassagePart6DetailDto(
            entity.Id.Value,
            entity.PassageTitle,
            entity.PassageText,
            entity.Explanation,
            entity.ToeicPart6Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)),
            entity.Questions.OrderBy(q => q.OrderIndex).Select(q => new ToeicQuestionPart6WithAnswersDto(
                q.Id.Value, q.OrderIndex, q.Explanation,
                q.Answers.Select(a => new ToeicPart6AnswerDto(a.Id.Value, a.Text, a.IsCorrect))
            )),
            entity.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))
        );

        return Result.Success(dto);
    }
}
