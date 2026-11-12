namespace EnglishService.UseCases.Toeic;

public record ToeicPart7AnswerDto(int Id, string Text, bool IsCorrect);

public record ToeicQuestionPart7WithAnswersDto(int Id, int OrderIndex, string QuestionText, string? Explanation, IEnumerable<ToeicPart7AnswerDto> Answers);

public record ToeicPassagePart7Dto(int Id, int OrderIndex, string PassageType, string? PassageTitle, string PassageText);

public record ToeicPassageSetPart7WithQuestionsDto(int Id, int PassageCount, string? Explanation, IEnumerable<QuestionTagRefDto> Tags, IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics, IEnumerable<ToeicPassagePart7Dto> Passages, IEnumerable<ToeicQuestionPart7WithAnswersDto> Questions);

public interface IGetRandomToeicPassageSetPart7sService
{
    Task<List<ToeicPassageSetPart7WithQuestionsDto>> GetRandomAsync(int[]? tagIds, int count, int userId, CancellationToken ct);
}
