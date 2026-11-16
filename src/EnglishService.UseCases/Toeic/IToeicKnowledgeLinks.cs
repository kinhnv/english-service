using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic;

/// <summary>The knowledges (knowledge-service ids) of one question, by its item and position; replaces the ones it had.</summary>
public record ToeicKnowledgeLink(int ItemId, int OrderIndex, IReadOnlyList<int> KnowledgeIds);

public interface IToeicKnowledgeLinks
{
  /// <summary>All or nothing. Null = every link resolved and saved (count in <paramref name="updated"/>); otherwise the
  /// first problem (unknown item of the part, or no question at that position).</summary>
  Task<(int Updated, string? Error)> SetAsync(ToeicPart part, IReadOnlyList<ToeicKnowledgeLink> links, CancellationToken ct);
}
