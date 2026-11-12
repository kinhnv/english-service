using EnglishService.Core.EnglishAggregate;
using Microsoft.EntityFrameworkCore;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Infrastructure.Toeic;

public class GetRandomToeicPassagePart6sService(AppDbContext _db) : IGetRandomToeicPassagePart6sService
{
    public async Task<List<ToeicPassagePart6WithQuestionsDto>> GetRandomAsync(int[]? tagIds, int count, int userId, CancellationToken ct)
    {
        var clampedCount = Math.Clamp(count, 1, 20);
        var userIdValue = UserId.From(userId);
        var tagIdValues = tagIds?.Select(t => TagId.From(t)).ToArray();

        IQueryable<ToeicPassagePart6> query = _db.ToeicPassagePart6s
            .AsNoTracking()
            .Include(p => p.Questions).ThenInclude(q => q.Answers)
            .Include(p => p.ToeicPart6Tags).ThenInclude(pt => pt.Tag)
            .Include(p => p.KnowledgeLinks).ThenInclude(k => k.KnowledgeTopic);

        if (tagIdValues is { Length: > 0 })
        {
            query = query.Where(p => p.ToeicPart6Tags.Any(pt => tagIdValues.Contains(pt.TagId)));
        }

        var passages = await query.ToListAsync(ct);

        var questionIds = passages.SelectMany(p => p.Questions).Select(q => q.Id).ToHashSet();

        var scores = await _db.UserToeicPart6QuestionScores
            .Where(s => s.UserId == userIdValue && questionIds.Contains(s.ToeicQuestionPart6Id))
            .ToListAsync(ct);

        var scoreByQuestionId = scores
            .GroupBy(s => s.ToeicQuestionPart6Id)
            .ToDictionary(g => g.Key, g => g.Average(s => s.Score));

        var result = passages
            .Select(p => (
                Passage: p,
                AvgScore: p.Questions.Count > 0
                    ? p.Questions.Average(q => scoreByQuestionId.GetValueOrDefault(q.Id))
                    : 0
            ))
            .OrderBy(x => x.AvgScore)
            .ThenBy(_ => Random.Shared.Next())
            .Take(clampedCount)
            .Select(x => MapToDto(x.Passage))
            .ToList();

        return result;
    }

    private static ToeicPassagePart6WithQuestionsDto MapToDto(ToeicPassagePart6 passage)
    {
        return new ToeicPassagePart6WithQuestionsDto(
            passage.Id.Value,
            passage.PassageTitle,
            passage.PassageText,
            passage.Explanation,
            passage.ToeicPart6Tags.Select(pt => new QuestionTagRefDto(pt.Tag!.Id.Value, pt.Tag!.Name)),
            passage.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)),
            passage.Questions
                .OrderBy(q => q.OrderIndex)
                .Select(q => new ToeicQuestionPart6WithAnswersDto(
                    q.Id.Value,
                    q.OrderIndex,
                    q.Explanation,
                    q.Answers.Select(a => new ToeicPart6AnswerDto(a.Id.Value, a.Text, a.IsCorrect)))));
    }
}
