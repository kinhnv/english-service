namespace EnglishService.Web.Common;

public class PagedRequest
{
    public int Page { get; set; } = 1;
    public int Take { get; set; } = 20;
}

public record PagedResponse<T>(IReadOnlyList<T> Items, int TotalCount);

