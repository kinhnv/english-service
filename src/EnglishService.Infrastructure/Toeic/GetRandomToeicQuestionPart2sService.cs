using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;
using Microsoft.EntityFrameworkCore;

namespace EnglishService.Infrastructure.Toeic;

public class GetRandomToeicQuestionPart2sService(AppDbContext _context) : IGetRandomToeicQuestionPart2sService
{
    public async Task<IEnumerable<ToeicQuestionPart2WithAnswersDto>> GetRandomAsync(UserId userId, int[]? tagIds, int count, CancellationToken ct)
    {
        var clampedCount = Math.Min(count, 100);
        var userIdValue = userId;
        var tagIdValues = tagIds?.Select(TagId.From).ToArray();

        var questions = await _context.ToeicQuestionPart2s
            .AsNoTracking()
            .Include(q => q.Answers)
            .Include(q => q.ToeicQuestionPart2Tags)
            .Include(q => q.KnowledgeLinks).ThenInclude(k => k.KnowledgeTopic)
            .GroupJoin(
                _context.UserToeicPart2QuestionScores.Where(s => s.UserId == userIdValue),
                q => q.Id,
                s => s.ToeicQuestionPart2Id,
                (q, scores) => new { q, Score = scores.Select(s => s.Score).FirstOrDefault() })
            .Where(x => tagIdValues == null || tagIdValues.Length == 0 || x.q.ToeicQuestionPart2Tags.Any(t => tagIdValues.Contains(t.TagId)))
            .OrderBy(x => x.Score)
            .ThenBy(_ => Guid.NewGuid())
            .Take(clampedCount)
            .ToListAsync(ct);

        return questions.Select(x =>
        {
            var answers = x.q.Answers.OrderBy(a => a.Id.Value);
            return new ToeicQuestionPart2WithAnswersDto(
                x.q.Id.Value,
                x.q.AudioUrl,
                x.q.QuestionText,
                x.q.Explanation,
                answers.Select(a => new ToeicPart2AnswerDto(a.Id.Value, a.Text, a.IsCorrect)),
                x.q.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)));
        }).ToList();
    }
}
