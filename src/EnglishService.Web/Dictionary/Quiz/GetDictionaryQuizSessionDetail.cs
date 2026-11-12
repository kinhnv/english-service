using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Dictionary;
using EnglishService.UseCases.Dictionary.GetDictionaryQuizSessionDetail;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Dictionary.Quiz;

public record GetDictionaryQuizSessionDetailRequest
{
    public const string Route = "/api/dictionary/quiz/sessions/{Id}";
    public int Id { get; set; }
}

public record GetDictionaryQuizSessionDetailResponse(
    int Id,
    DateTime StartedAt,
    int TotalQuestions,
    int CorrectCount,
    IReadOnlyList<SessionAnswerResponse> Answers);

public record SessionAnswerResponse(
    int WordId,
    string Word,
    string WordType,
    string VietnameseMeaning,
    int Score,
    bool IsCorrect,
    string Mode);

public class GetDictionaryQuizSessionDetail(IMediator mediator)
    : Endpoint<GetDictionaryQuizSessionDetailRequest, Results<Ok<GetDictionaryQuizSessionDetailResponse>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get(GetDictionaryQuizSessionDetailRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Results<Ok<GetDictionaryQuizSessionDetailResponse>, NotFound, ProblemHttpResult>>
        ExecuteAsync(GetDictionaryQuizSessionDetailRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new GetDictionaryQuizSessionDetailQuery(req.Id), ct);

        return result.ToGetByIdResult(dto => new GetDictionaryQuizSessionDetailResponse(
            dto.Id,
            dto.StartedAt,
            dto.TotalQuestions,
            dto.CorrectCount,
            dto.Answers.Select(a => new SessionAnswerResponse(
                a.WordId,
                a.Word,
                a.WordType,
                a.VietnameseMeaning,
                a.Score,
                a.IsCorrect,
                a.Mode
            )).ToList()
        ));
    }
}
