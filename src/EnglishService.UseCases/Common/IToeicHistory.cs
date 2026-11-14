using System.Linq.Expressions;

namespace EnglishService.UseCases.Common;

/// <summary>Whether TOEIC questions were already answered in a quiz session. Answered questions cannot be deleted
/// (the session history points at them), so deletes answer 409 instead of failing on the foreign key.</summary>
public interface IToeicHistory
{
  /// <summary>Any session answer of type <typeparamref name="TAnswer"/> matching <paramref name="predicate"/>.</summary>
  Task<bool> AnyAnswerAsync<TAnswer>(Expression<Func<TAnswer, bool>> predicate, CancellationToken ct) where TAnswer : class;
}

public static class ToeicHistoryErrors
{
  public const string InUse = "Câu hỏi đã có lịch sử làm bài nên không xoá được (sửa nội dung thì vẫn được).";
}
