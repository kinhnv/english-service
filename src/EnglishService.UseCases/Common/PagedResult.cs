namespace EnglishService.UseCases.Common;

public record PagedList<T>(IReadOnlyList<T> Items, int TotalCount);
