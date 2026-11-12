using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part5;

public record ToeicAnswerDto(int Id, string Text, bool IsCorrect);

public record ToeicQuestionPart5DetailDto(
    int Id,
    string Text,
    string? Explanation,
    IEnumerable<QuestionTagRefDto> Tags,
    IEnumerable<ToeicAnswerDto> Answers,
    IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics);

public record GetToeicQuestionPart5Query(int Id) : IQuery<Result<ToeicQuestionPart5DetailDto>>;

public class GetToeicQuestionPart5Handler(IReadRepository<ToeicQuestionPart5> _repository)
  : IQueryHandler<GetToeicQuestionPart5Query, Result<ToeicQuestionPart5DetailDto>>
{
    public async ValueTask<Result<ToeicQuestionPart5DetailDto>> Handle(GetToeicQuestionPart5Query query, CancellationToken ct)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicQuestionPart5ByIdSpec(ToeicQuestionPart5Id.From(query.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        var dto = new ToeicQuestionPart5DetailDto(
            entity.Id.Value,
            entity.Text,
            entity.Explanation,
            entity.ToeicQuestionPart5Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)),
            entity.Answers.Select(a => new ToeicAnswerDto(a.Id.Value, a.Text, a.IsCorrect)),
            entity.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)));

        return Result.Success(dto);
    }
}
