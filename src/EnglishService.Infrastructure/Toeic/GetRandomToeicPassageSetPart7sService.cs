using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class GetRandomToeicPassageSetPart7sService(AppDbContext _db) : IGetRandomToeicPassageSetPart7sService
{
    public async Task<List<ToeicPassageSetPart7WithQuestionsDto>> GetRandomAsync(int[]? tagIds, int count, int userId, CancellationToken ct)
    {
        var clampedCount = Math.Clamp(count, 1, 20);
        var userIdValue = UserId.From(userId);
        var tagIdValues = tagIds?.Select(t => TagId.From(t)).ToArray();

        IQueryable<ToeicPassageSetPart7> query = _db.ToeicPassageSetPart7s
            .AsNoTracking()
            .Include(s => s.Passages)
            .Include(s => s.Questions).ThenInclude(q => q.Answers)
            .Include(s => s.ToeicPart7Tags).ThenInclude(t => t.Tag)
            .Include(s => s.KnowledgeLinks).ThenInclude(k => k.KnowledgeTopic);

        if (tagIdValues is { Length: > 0 })
        {
            query = query.Where(s => s.ToeicPart7Tags.Any(t => tagIdValues.Contains(t.TagId)));
        }

        var sets = await query.ToListAsync(ct);

        var questionIds = sets.SelectMany(s => s.Questions).Select(q => q.Id).ToHashSet();

        var scores = await _db.UserToeicPart7QuestionScores
            .Where(s => s.UserId == userIdValue && questionIds.Contains(s.ToeicQuestionPart7Id))
            .ToListAsync(ct);

        var scoreByQuestionId = scores
            .GroupBy(s => s.ToeicQuestionPart7Id)
            .ToDictionary(g => g.Key, g => g.Average(s => s.Score));

        var result = sets
            .Select(s => (
                Set: s,
                AvgScore: s.Questions.Count > 0
                    ? s.Questions.Average(q => scoreByQuestionId.GetValueOrDefault(q.Id))
                    : 0
            ))
            .OrderBy(x => x.AvgScore)
            .ThenBy(_ => Random.Shared.Next())
            .Take(clampedCount)
            .Select(x => MapToDto(x.Set))
            .ToList();

        return result;
    }

    private static ToeicPassageSetPart7WithQuestionsDto MapToDto(ToeicPassageSetPart7 set)
    {
        return new ToeicPassageSetPart7WithQuestionsDto(
            set.Id.Value,
            set.PassageCount,
            set.Explanation,
            set.ToeicPart7Tags.Select(t => new QuestionTagRefDto(t.Tag!.Id.Value, t.Tag!.Name)),
            set.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)),
            set.Passages
                .OrderBy(p => p.OrderIndex)
                .Select(p => new ToeicPassagePart7Dto(
                    p.Id.Value,
                    p.OrderIndex,
                    p.PassageType.Name,
                    p.PassageTitle,
                    p.PassageText)),
            set.Questions
                .OrderBy(q => q.OrderIndex)
                .Select(q => new ToeicQuestionPart7WithAnswersDto(
                    q.Id.Value,
                    q.OrderIndex,
                    q.QuestionText,
                    q.Explanation,
                    q.Answers.Select(a => new ToeicPart7AnswerDto(a.Id.Value, a.Text, a.IsCorrect)))));
    }
}
