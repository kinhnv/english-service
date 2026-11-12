using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part1;

public record GetToeicQuestionPart1Query(int Id) : IQuery<Result<ToeicQuestionPart1DetailDto>>;

public class GetToeicQuestionPart1Handler(IReadRepository<ToeicQuestionPart1> _repository)
    : IQueryHandler<GetToeicQuestionPart1Query, Result<ToeicQuestionPart1DetailDto>>
{
    public async ValueTask<Result<ToeicQuestionPart1DetailDto>> Handle(GetToeicQuestionPart1Query query, CancellationToken ct)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicQuestionPart1ByIdSpec(ToeicQuestionPart1Id.From(query.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        var dto = new ToeicQuestionPart1DetailDto(
            entity.Id.Value,
            entity.ImageUrl,
            entity.AudioUrl,
            entity.Explanation,
            entity.ToeicQuestionPart1Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)),
            entity.Answers.Select(a => new ToeicPart1AnswerDto(a.Id.Value, a.Text, a.IsCorrect)),
            entity.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)));

        return Result.Success(dto);
    }
}
