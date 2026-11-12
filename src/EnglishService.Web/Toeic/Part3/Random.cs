using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Toeic.Part3;
using EnglishService.Web.Extensions;

namespace EnglishService.Web.Toeic.Part3;

public record GetRandomToeicConversationPart3sRequest
{
    public string? Tags { get; set; }
    public int Count { get; set; } = 5;
}

public class GetRandomToeicConversationPart3sValidator : Validator<GetRandomToeicConversationPart3sRequest>
{
    public GetRandomToeicConversationPart3sValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).LessThanOrEqualTo(20);
    }
}

public class GetRandomToeicConversationPart3sEndpoint(IMediator mediator)
    : Endpoint<GetRandomToeicConversationPart3sRequest, Ok<List<ToeicConversationPart3DetailDto>>>
{
    public override void Configure()
    {
        Get("/api/toeic/toeic-conversation-part3s/random");
        Tags("Toeic.Part3");
    }

    public override async Task<Ok<List<ToeicConversationPart3DetailDto>>> ExecuteAsync(
        GetRandomToeicConversationPart3sRequest req, CancellationToken ct)
    {
        var tagIds = req.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();

        var result = await mediator.Send(new GetRandomToeicConversationPart3sQuery(tagIds ?? [], req.Count), ct);
        return result.ToOkOnlyResult(conversations => conversations);
    }
}
