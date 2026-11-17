using System.Security.Claims;
using FluentValidation;
using EnglishService.Core.LearningAggregate;
using EnglishService.UseCases.Learning;
using EnglishService.Web.Configurations;

namespace EnglishService.Web.Learning;

internal static class LearningUser
{
  public static int Id(ClaimsPrincipal user) => int.Parse(user.FindFirstValue(InternalUser.IdClaim)!);
}

/// <summary>English learning PWA: every word and TOEIC reading item (parts 5–7), for offline use (scores come from the sync endpoint).</summary>
// No request DTO on purpose: with one, FastEndpoints parses a JSON body whenever the client sends
// Content-Type: application/json, and an empty GET body then fails with 400.
public class GetLearningContent(ILearningService _learning) : EndpointWithoutRequest<LearningContentDto>
{
  public const string Route = "/api/english/app/content";

  public override void Configure()
  {
    Get(Route);
    Tags("Learning");
    Summary(s => s.Summary = "Learning app: all dictionary words (with tag names and root id) and TOEIC part 5–7 items");
  }

  public override Task<LearningContentDto> ExecuteAsync(CancellationToken ct) => _learning.GetContentAsync(ct);
}

public record SyncWordScoresRequest
{
  public const string Route = "/api/english/app/scores/sync";
  /// <summary>Client-generated; resending the same batch (lost answer) does not count its deltas twice.</summary>
  public Guid BatchId { get; set; }
  public IReadOnlyList<WordScoreDelta> Entries { get; set; } = [];
  /// <summary>TOEIC question deltas, in the same batch (counted once with it).</summary>
  public IReadOnlyList<ToeicScoreDelta> ToeicEntries { get; set; } = [];
  /// <summary>Personal word tags put on/taken off ("hard" / "unknown"), in order, in the same batch (applied once with it).</summary>
  public IReadOnlyList<WordMarkOp> WordMarks { get; set; } = [];
}

/// <param name="MarkedWords">Every personal tag the user put on a word.</param>
public record SyncWordScoresResponse(IReadOnlyList<WordScoreDto> Scores, IReadOnlyList<ToeicScoreDto> ToeicScores, IReadOnlyList<WordMarkDto> MarkedWords);

public class SyncWordScoresValidator : Validator<SyncWordScoresRequest>
{
  public const int MaxEntries = 2000;

  public SyncWordScoresValidator()
  {
    RuleFor(x => x.BatchId).NotEmpty();
    RuleFor(x => x.Entries).NotNull().Must(e => e.Count <= MaxEntries).WithMessage($"At most {MaxEntries} entries per sync.");
    RuleForEach(x => x.Entries).Must(e => e.WordId > 0).WithMessage("WordId must be positive.");
    RuleFor(x => x.ToeicEntries).NotNull().Must(e => e.Count <= MaxEntries).WithMessage($"At most {MaxEntries} TOEIC entries per sync.");
    RuleForEach(x => x.ToeicEntries).Must(e => e.QuestionId > 0).WithMessage("QuestionId must be positive.");
    RuleFor(x => x.WordMarks).NotNull().Must(e => e.Count <= MaxEntries).WithMessage($"At most {MaxEntries} word marks per sync.");
    RuleForEach(x => x.WordMarks).Must(e => e.WordId > 0 && WordMark.Tags.Contains(e.Tag))
      .WithMessage("A word mark needs a positive WordId and tag hard or unknown.");
  }
}

public class SyncWordScores(ILearningService _learning) : Endpoint<SyncWordScoresRequest, SyncWordScoresResponse>
{
  public override void Configure()
  {
    Post(SyncWordScoresRequest.Route);
    Tags("Learning");
    Summary(s => s.Summary = "Learning app: add the user's word and TOEIC question score deltas and personal word tags (once per batchId) and get all their scores and word tags back; empty entries = just read");
  }

  public override async Task<SyncWordScoresResponse> ExecuteAsync(SyncWordScoresRequest req, CancellationToken ct)
  {
    var scores = await _learning.SyncAsync(LearningUser.Id(User), req.BatchId, req.Entries, req.ToeicEntries, req.WordMarks, ct);
    return new(scores.Words, scores.Toeic, scores.Marks);
  }
}
