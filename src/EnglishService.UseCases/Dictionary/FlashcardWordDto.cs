namespace EnglishService.UseCases.Dictionary;

public record FlashcardWordDto(int Id, string Word, string WordType, string? Pronunciation, string VietnameseMeaning, int Score);
