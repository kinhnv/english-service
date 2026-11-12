using Microsoft.EntityFrameworkCore;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part3;

namespace EnglishService.Infrastructure.Toeic;

public class GetRandomToeicConversationPart3sService(AppDbContext _db) : IGetRandomToeicConversationPart3sService
{
    public async Task<List<ToeicConversationPart3DetailDto>> GetRandomAsync(int[]? tagIds, int count, int userId, CancellationToken ct)
    {
        var clampedCount = Math.Clamp(count, 1, 20);
        var userIdValue = UserId.From(userId);
        var tagIdValues = tagIds?.Select(t => TagId.From(t)).ToArray();

        IQueryable<ToeicConversationPart3> query = _db.ToeicConversationPart3s
            .AsNoTracking()
            .Include(c => c.Questions).ThenInclude(q => q.Answers)
            .Include(c => c.ToeicPart3Tags).ThenInclude(ct => ct.Tag)
            .Include(c => c.KnowledgeLinks).ThenInclude(k => k.KnowledgeTopic);

        if (tagIdValues is { Length: > 0 })
        {
            query = query.Where(c => c.ToeicPart3Tags.Any(t => tagIdValues.Contains(t.TagId)));
        }

        var conversations = await query.ToListAsync(ct);

        var questionIds = conversations.SelectMany(c => c.Questions).Select(q => q.Id).ToHashSet();

        var scores = await _db.UserToeicPart3QuestionScores
            .Where(s => s.UserId == userIdValue && questionIds.Contains(s.ToeicQuestionPart3Id))
            .ToListAsync(ct);

        var scoreByQuestionId = scores
            .GroupBy(s => s.ToeicQuestionPart3Id)
            .ToDictionary(g => g.Key, g => g.Average(s => s.Score));

        var result = conversations
            .Select(c => (
                Conversation: c,
                AvgScore: c.Questions.Count > 0
                    ? c.Questions.Average(q => scoreByQuestionId.GetValueOrDefault(q.Id))
                    : 0
            ))
            .OrderBy(x => x.AvgScore)
            .ThenBy(_ => Random.Shared.Next())
            .Take(clampedCount)
            .Select(x => MapToDto(x.Conversation))
            .ToList();

        return result;
    }

    private static ToeicConversationPart3DetailDto MapToDto(ToeicConversationPart3 c)
    {
        return new ToeicConversationPart3DetailDto(
            c.Id.Value,
            c.AudioUrl,
            c.ConversationText,
            c.Explanation,
            c.ToeicPart3Tags.Select(t => new QuestionTagRefDto(t.Tag!.Id.Value, t.Tag!.Name)),
            c.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)),
            c.Questions
                .OrderBy(q => q.OrderIndex)
                .Select(q => new ToeicPart3QuestionDto(
                    q.Id.Value,
                    q.OrderIndex,
                    q.QuestionText,
                    q.Explanation,
                    q.Answers.Select(a => new ToeicPart3AnswerDto(a.Id.Value, a.Text, a.IsCorrect)))));
    }
}
