using Ardalis.Result;
using EnglishService.Core.Interfaces;

namespace EnglishService.UseCases.Dictionary.GetDictionaryQuizSetup;

public record GetDictionaryQuizSetupQuery(int Count, int? TagId, string? WordType)
    : IQuery<Result<IReadOnlyList<FlashcardWordDto>>>;

public class GetDictionaryQuizSetupHandler(IGetDictionaryQuizCandidateWordsQueryService _queryService, ICurrentUserService _currentUserService)
    : IQueryHandler<GetDictionaryQuizSetupQuery, Result<IReadOnlyList<FlashcardWordDto>>>
{
    public async ValueTask<Result<IReadOnlyList<FlashcardWordDto>>> Handle(
        GetDictionaryQuizSetupQuery query, CancellationToken ct)
    {
        var userId = await _currentUserService.GetCurrentUserIdAsync(ct);
        var candidates = (await _queryService.GetCandidatesAsync(userId, query.TagId, query.WordType, ct)).ToList();
        if (candidates.Count == 0)
            return Result.Success<IReadOnlyList<FlashcardWordDto>>(Array.Empty<FlashcardWordDto>());

        // Step 9: 4 buckets by score
        var bucketA = candidates.Where(w => w.Score <= 2).ToList();
        var bucketB = candidates.Where(w => w.Score is > 2 and <= 4).ToList();
        var bucketC = candidates.Where(w => w.Score is > 4 and <= 6).ToList();
        var bucketD = candidates.Where(w => w.Score > 6).ToList();

        // Step 10: quota — D gets the remainder
        var baseQuota = query.Count / 4;
        var dQuota = baseQuota + query.Count % 4;

        // Step 11: shuffle each bucket, take min(bucket.Count, quota)
        var rng = Random.Shared;
        var takenA = bucketA.OrderBy(_ => rng.Next()).Take(baseQuota).ToList();
        var takenB = bucketB.OrderBy(_ => rng.Next()).Take(baseQuota).ToList();
        var takenC = bucketC.OrderBy(_ => rng.Next()).Take(baseQuota).ToList();
        var takenD = bucketD.OrderBy(_ => rng.Next()).Take(dQuota).ToList();

        // Remaining untaken per bucket for cascade
        var remainingA = bucketA.Except(takenA).ToList();
        var remainingB = bucketB.Except(takenB).ToList();
        var remainingC = bucketC.Except(takenC).ToList();

        // Step 12: Cascade shortfall from high to low
        // D → C → B → A
        var dShortfall = dQuota - takenD.Count;
        if (dShortfall > 0)
        {
            var fill = remainingC.OrderBy(_ => rng.Next()).Take(dShortfall).ToList();
            takenD.AddRange(fill);
            remainingC = remainingC.Except(fill).ToList();
            dShortfall -= fill.Count;
        }
        if (dShortfall > 0)
        {
            var fill = remainingB.OrderBy(_ => rng.Next()).Take(dShortfall).ToList();
            takenD.AddRange(fill);
            remainingB = remainingB.Except(fill).ToList();
            dShortfall -= fill.Count;
        }
        if (dShortfall > 0)
        {
            var fill = remainingA.OrderBy(_ => rng.Next()).Take(dShortfall).ToList();
            takenD.AddRange(fill);
            remainingA = remainingA.Except(fill).ToList();
        }

        // C → B → A
        var cShortfall = baseQuota - takenC.Count;
        if (cShortfall > 0)
        {
            var fill = remainingB.OrderBy(_ => rng.Next()).Take(cShortfall).ToList();
            takenC.AddRange(fill);
            remainingB = remainingB.Except(fill).ToList();
            cShortfall -= fill.Count;
        }
        if (cShortfall > 0)
        {
            var fill = remainingA.OrderBy(_ => rng.Next()).Take(cShortfall).ToList();
            takenC.AddRange(fill);
            remainingA = remainingA.Except(fill).ToList();
        }

        // B → A
        var bShortfall = baseQuota - takenB.Count;
        if (bShortfall > 0)
        {
            var fill = remainingA.OrderBy(_ => rng.Next()).Take(bShortfall).ToList();
            takenB.AddRange(fill);
            remainingA = remainingA.Except(fill).ToList();
        }

        // Combine all taken
        var result = new List<FlashcardWordDto>(takenA.Count + takenB.Count + takenC.Count + takenD.Count);
        result.AddRange(takenA);
        result.AddRange(takenB);
        result.AddRange(takenC);
        result.AddRange(takenD);

        // Step 13: If still under Count, add all remaining candidates
        if (result.Count < query.Count)
        {
            var allRemaining = candidates.Except(result).ToList();
            result.AddRange(allRemaining);
        }

        // Step 14: Shuffle final result
        result = result.OrderBy(_ => rng.Next()).ToList();

        return Result.Success<IReadOnlyList<FlashcardWordDto>>(result);
    }
}
