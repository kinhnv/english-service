namespace EnglishService.UseCases.Toeic;

public record ToeicQuestionPart2SummaryDto(int Id, string? AudioUrl, string QuestionText, string? Explanation, IEnumerable<QuestionTagRefDto> Tags);

public record ToeicQuestionPart2DetailDto(int Id, string? AudioUrl, string QuestionText, string? Explanation, IEnumerable<QuestionTagRefDto> Tags, IEnumerable<ToeicPart2AnswerDto> Answers, IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics);

public record ToeicQuestionPart2WithAnswersDto(int Id, string? AudioUrl, string QuestionText, string? Explanation, IEnumerable<ToeicPart2AnswerDto> Answers, IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics);

public record ToeicPart2AnswerDto(int Id, string Text, bool IsCorrect);

public interface IListToeicQuestionPart2QueryService
{
    Task<PagedList<ToeicQuestionPart2SummaryDto>> ListAsync(string? search, IEnumerable<int> tags, int page, int pageSize, CancellationToken ct);
}
