using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part2;

public record GetToeicQuestionPart2Query(int Id) : IQuery<Result<ToeicQuestionPart2DetailDto>>;

public class GetToeicQuestionPart2Handler(IReadRepository<ToeicQuestionPart2> _repository)
    : IQueryHandler<GetToeicQuestionPart2Query, Result<ToeicQuestionPart2DetailDto>>
{
    public async ValueTask<Result<ToeicQuestionPart2DetailDto>> Handle(GetToeicQuestionPart2Query query, CancellationToken ct)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicQuestionPart2ByIdSpec(ToeicQuestionPart2Id.From(query.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        var dto = new ToeicQuestionPart2DetailDto(
            entity.Id.Value,
            entity.AudioUrl,
            entity.QuestionText,
            entity.Explanation,
            entity.ToeicQuestionPart2Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)),
            entity.Answers.Select(a => new ToeicPart2AnswerDto(a.Id.Value, a.Text, a.IsCorrect)),
            entity.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)));

        return Result.Success(dto);
    }
}
