namespace EnglishService.UseCases.Toeic;

public record ToeicPart6AnswerDto(int Id, string Text, bool IsCorrect);

public record ToeicQuestionPart6WithAnswersDto(int Id, int OrderIndex, string? Explanation, IEnumerable<ToeicPart6AnswerDto> Answers);

public record ToeicPassagePart6WithQuestionsDto(int Id, string? PassageTitle, string PassageText, string? Explanation, IEnumerable<QuestionTagRefDto> Tags, IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics, IEnumerable<ToeicQuestionPart6WithAnswersDto> Questions);

public interface IGetRandomToeicPassagePart6sService
{
    Task<List<ToeicPassagePart6WithQuestionsDto>> GetRandomAsync(int[]? tagIds, int count, int userId, CancellationToken ct);
}
