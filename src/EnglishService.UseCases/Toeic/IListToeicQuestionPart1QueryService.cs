namespace EnglishService.UseCases.Toeic;

public record ToeicQuestionPart1SummaryDto(int Id, string ImageUrl, string? AudioUrl, string? Explanation, IEnumerable<QuestionTagRefDto> Tags);

public record KnowledgeTopicRefDto(int Id, string Title);

public record ToeicQuestionPart1DetailDto(int Id, string ImageUrl, string? AudioUrl, string? Explanation, IEnumerable<QuestionTagRefDto> Tags, IEnumerable<ToeicPart1AnswerDto> Answers, IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics);

public record ToeicQuestionPart1WithAnswersDto(int Id, string ImageUrl, string? AudioUrl, string? Explanation, IEnumerable<ToeicPart1AnswerDto> Answers, IEnumerable<KnowledgeTopicRefDto> KnowledgeTopics);

public record ToeicPart1AnswerDto(int Id, string Text, bool IsCorrect);

public interface IListToeicQuestionPart1QueryService
{
    Task<PagedList<ToeicQuestionPart1SummaryDto>> ListAsync(string? search, int[]? tagIds, int page, int take, CancellationToken ct);
}
