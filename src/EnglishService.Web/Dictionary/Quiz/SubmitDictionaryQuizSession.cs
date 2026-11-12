using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Dictionary;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Dictionary.Quiz;

public record SubmitQuizAnswerItemRequest
{
    public int WordId { get; set; }
    public bool IsCorrect { get; set; }
    public string Mode { get; set; } = string.Empty;
}

public record SubmitDictionaryQuizSessionRequest
{
    public const string Route = "/api/dictionary/quiz/sessions";
    public List<SubmitQuizAnswerItemRequest> Answers { get; set; } = [];
}

public record SubmitDictionaryQuizSessionResponse(int SessionId);

public class SubmitDictionaryQuizSessionValidator : Validator<SubmitDictionaryQuizSessionRequest>
{
    public SubmitDictionaryQuizSessionValidator()
    {
        RuleFor(x => x.Answers).NotEmpty();
        RuleForEach(x => x.Answers).ChildRules(item =>
        {
            item.RuleFor(x => x.WordId).GreaterThan(0);
            item.RuleFor(x => x.Mode).Must(m => m == "multiple_choice" || m == "dictation" || m == "word_type_choice" || m == "pronunciation_choice" || m == "listening_choice")
                .WithMessage("Mode must be 'multiple_choice', 'dictation', 'word_type_choice', 'pronunciation_choice', or 'listening_choice'");
        });
    }
}

public class SubmitDictionaryQuizSession(IMediator mediator)
    : Endpoint<SubmitDictionaryQuizSessionRequest, Results<Created<SubmitDictionaryQuizSessionResponse>, ValidationProblem, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post(SubmitDictionaryQuizSessionRequest.Route);
        Tags("Dictionary");
    }

    public override async Task<Results<Created<SubmitDictionaryQuizSessionResponse>, ValidationProblem, ProblemHttpResult>>
        ExecuteAsync(SubmitDictionaryQuizSessionRequest req, CancellationToken ct)
    {
        var answers = req.Answers
            .Select(a => new SubmitQuizAnswerItem(a.WordId, a.IsCorrect, a.Mode))
            .ToList();

        var result = await mediator.Send(
            new SubmitDictionaryQuizSessionCommand(answers), ct);

        return result.ToCreatedResult(
            id => $"/api/dictionary/quiz/sessions/{id.Value}",
            id => new SubmitDictionaryQuizSessionResponse(id.Value));
    }
}
