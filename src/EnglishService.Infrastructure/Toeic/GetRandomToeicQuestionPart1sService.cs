using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;
using Microsoft.EntityFrameworkCore;

namespace EnglishService.Infrastructure.Toeic;

public class GetRandomToeicQuestionPart1sService(AppDbContext _context) : IGetRandomToeicQuestionPart1sService
{
    public async Task<List<ToeicQuestionPart1WithAnswersDto>> GetRandomAsync(UserId userId, int[]? tagIds, int count, CancellationToken ct)
    {
        var clampedCount = Math.Min(count, 100);
        var tagIdValues = tagIds?.Select(t => TagId.From(t)).ToArray();

        var questions = await _context.ToeicQuestionPart1s
            .AsNoTracking()
            .Include(q => q.Answers)
            .Include(q => q.ToeicQuestionPart1Tags)
            .Include(q => q.KnowledgeLinks).ThenInclude(k => k.KnowledgeTopic)
            .GroupJoin(
                _context.UserToeicPart1QuestionScores.Where(s => s.UserId == userId),
                q => q.Id,
                s => s.ToeicQuestionPart1Id,
                (q, scores) => new { q, Score = scores.Select(s => s.Score).FirstOrDefault() })
            .Where(x => tagIdValues == null || tagIdValues.Length == 0 || x.q.ToeicQuestionPart1Tags.Any(t => tagIdValues.Contains(t.TagId)))
            .OrderBy(x => x.Score)
            .ThenBy(_ => Guid.NewGuid())
            .Take(clampedCount)
            .ToListAsync(ct);

        return questions.Select(x =>
        {
            var answers = x.q.Answers.OrderBy(a => a.Id.Value);
            return new ToeicQuestionPart1WithAnswersDto(
                x.q.Id.Value,
                x.q.ImageUrl,
                x.q.AudioUrl,
                x.q.Explanation,
                answers.Select(a => new ToeicPart1AnswerDto(a.Id.Value, a.Text, a.IsCorrect)),
                x.q.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)));
        }).ToList();
    }
}
