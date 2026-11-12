namespace EnglishService.UseCases.Toeic;

public record ToeicPart4AnswerDto(int Id, string Text, bool IsCorrect);

public record ToeicQuestionPart4WithAnswersDto(int Id, int OrderIndex, string QuestionText, string? Explanation, IEnumerable<ToeicPart4AnswerDto> Answers);

public record ToeicTalkPart4WithQuestionsDto(int Id, string? AudioUrl, string TalkText, string? Explanation, IEnumerable<QuestionTagRefDto> Tags, IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics, IEnumerable<ToeicQuestionPart4WithAnswersDto> Questions);

public interface IGetRandomToeicTalkPart4sService
{
    Task<List<ToeicTalkPart4WithQuestionsDto>> GetRandomAsync(int[]? tagIds, int count, int userId, CancellationToken ct);
}
