namespace EnglishService.UseCases.Toeic;

public record ImportError(int Index, string Text, string Reason);
public record ImportResult(int Imported, int Skipped, IEnumerable<ImportError> Errors);
