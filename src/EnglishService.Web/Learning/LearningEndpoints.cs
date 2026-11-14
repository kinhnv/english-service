using System.Security.Claims;
using FluentValidation;
using EnglishService.UseCases.Learning;
using EnglishService.Web.Configurations;

namespace EnglishService.Web.Learning;

internal static class LearningUser
{
  public static int Id(ClaimsPrincipal user) => int.Parse(user.FindFirstValue(InternalUser.IdClaim)!);
}

/// <summary>English learning PWA: every word, for offline use (scores come from the sync endpoint).</summary>
// No request DTO on purpose: with one, FastEndpoints parses a JSON body whenever the client sends
// Content-Type: application/json, and an empty GET body then fails with 400.
public class GetLearningContent(ILearningService _learning) : EndpointWithoutRequest<LearningContentDto>
{
  public const string Route = "/api/english/app/content";

  public override void Configure()
  {
    Get(Route);
    Tags("Learning");
    Summary(s => s.Summary = "Learning app: all dictionary words (with tag names and root id)");
  }

  public override Task<LearningContentDto> ExecuteAsync(CancellationToken ct) => _learning.GetContentAsync(ct);
}

public record SyncWordScoresRequest
{
  public const string Route = "/api/english/app/scores/sync";
  /// <summary>Client-generated; resending the same batch (lost answer) does not count its deltas twice.</summary>
  public Guid BatchId { get; set; }
  public IReadOnlyList<WordScoreDelta> Entries { get; set; } = [];
}

public record SyncWordScoresResponse(IReadOnlyList<WordScoreDto> Scores);

public class SyncWordScoresValidator : Validator<SyncWordScoresRequest>
{
  public const int MaxEntries = 2000;

  public SyncWordScoresValidator()
  {
    RuleFor(x => x.BatchId).NotEmpty();
    RuleFor(x => x.Entries).NotNull().Must(e => e.Count <= MaxEntries).WithMessage($"At most {MaxEntries} entries per sync.");
    RuleForEach(x => x.Entries).Must(e => e.WordId > 0).WithMessage("WordId must be positive.");
  }
}

public class SyncWordScores(ILearningService _learning) : Endpoint<SyncWordScoresRequest, SyncWordScoresResponse>
{
  public override void Configure()
  {
    Post(SyncWordScoresRequest.Route);
    Tags("Learning");
    Summary(s => s.Summary = "Learning app: add the user's score deltas (once per batchId) and get all their scores back; empty entries = just read");
  }

  public override async Task<SyncWordScoresResponse> ExecuteAsync(SyncWordScoresRequest req, CancellationToken ct)
    => new(await _learning.SyncAsync(LearningUser.Id(User), req.BatchId, req.Entries, ct));
}
