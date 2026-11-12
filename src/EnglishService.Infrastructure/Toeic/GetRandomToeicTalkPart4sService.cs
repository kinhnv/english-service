using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class GetRandomToeicTalkPart4sService(AppDbContext _db) : IGetRandomToeicTalkPart4sService
{
    public async Task<List<ToeicTalkPart4WithQuestionsDto>> GetRandomAsync(int[]? tagIds, int count, int userId, CancellationToken ct)
    {
        var clampedCount = Math.Clamp(count, 1, 20);
        var userIdValue = UserId.From(userId);
        var tagIdValues = tagIds?.Select(t => TagId.From(t)).ToArray();

        IQueryable<ToeicTalkPart4> query = _db.ToeicTalkPart4s
            .AsNoTracking()
            .Include(p => p.Questions).ThenInclude(q => q.Answers)
            .Include(p => p.ToeicPart4Tags).ThenInclude(pt => pt.Tag)
            .Include(p => p.KnowledgeLinks).ThenInclude(k => k.KnowledgeTopic);

        if (tagIdValues is { Length: > 0 })
        {
            query = query.Where(p => p.ToeicPart4Tags.Any(pt => tagIdValues.Contains(pt.TagId)));
        }

        var talks = await query.ToListAsync(ct);

        var questionIds = talks.SelectMany(p => p.Questions).Select(q => q.Id).ToHashSet();

        var scores = await _db.UserToeicPart4QuestionScores
            .Where(s => s.UserId == userIdValue && questionIds.Contains(s.ToeicQuestionPart4Id))
            .ToListAsync(ct);

        var scoreByQuestionId = scores
            .GroupBy(s => s.ToeicQuestionPart4Id)
            .ToDictionary(g => g.Key, g => g.Average(s => s.Score));

        var result = talks
            .Select(p => (
                Talk: p,
                AvgScore: p.Questions.Count > 0
                    ? p.Questions.Average(q => scoreByQuestionId.GetValueOrDefault(q.Id))
                    : 0
            ))
            .OrderBy(x => x.AvgScore)
            .ThenBy(_ => Random.Shared.Next())
            .Take(clampedCount)
            .Select(x => MapToDto(x.Talk))
            .ToList();

        return result;
    }

    private static ToeicTalkPart4WithQuestionsDto MapToDto(ToeicTalkPart4 talk)
    {
        return new ToeicTalkPart4WithQuestionsDto(
            talk.Id.Value,
            talk.AudioUrl,
            talk.TalkText,
            talk.Explanation,
            talk.ToeicPart4Tags.Select(pt => new QuestionTagRefDto(pt.Tag!.Id.Value, pt.Tag!.Name)),
            talk.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)),
            talk.Questions
                .OrderBy(q => q.OrderIndex)
                .Select(q => new ToeicQuestionPart4WithAnswersDto(
                    q.Id.Value,
                    q.OrderIndex,
                    q.QuestionText,
                    q.Explanation,
                    q.Answers.Select(a => new ToeicPart4AnswerDto(a.Id.Value, a.Text, a.IsCorrect)))));
    }
}
