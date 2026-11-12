using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.Infrastructure.Toeic;

public class GetRandomToeicQuestionPart5sService(AppDbContext _db) : IGetRandomToeicQuestionPart5sService
{
    public async Task<IEnumerable<ToeicQuestionPart5WithAnswersDto>> GetRandomAsync(UserId userId, int[] tagIds, int count, CancellationToken ct)
    {
        var clampedCount = Math.Min(count, 100);
        var tagIdValues = tagIds.Select(t => TagId.From(t)).ToArray();

        var questions = await _db.ToeicQuestionPart5s
            .AsNoTracking()
            .Include(q => q.Answers)
            .Include(q => q.ToeicQuestionPart5Tags)
                .ThenInclude(qt => qt.Tag)
            .Include(q => q.KnowledgeLinks).ThenInclude(k => k.KnowledgeTopic)
            .GroupJoin(
                _db.UserToeicQuestionScores.Where(s => s.UserId == userId),
                q => q.Id,
                s => s.ToeicQuestionPart5Id,
                (q, scores) => new { q, Score = scores.Select(s => s.Score).FirstOrDefault() })
            .Where(x => tagIdValues.Length == 0 || x.q.ToeicQuestionPart5Tags.Any(qt => tagIdValues.Contains(qt.TagId)))
            .OrderBy(x => x.Score)
            .ThenBy(_ => Guid.NewGuid())
            .Take(clampedCount)
            .ToListAsync(ct);

        return questions.Select(x =>
        {
            var q = x.q;
            var answers = q.Answers.ToArray();
            Random.Shared.Shuffle(answers);

            return new ToeicQuestionPart5WithAnswersDto(
                q.Id.Value,
                q.Text,
                q.Explanation,
                q.ToeicQuestionPart5Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)),
                answers.Select(a => new ToeicAnswerDto(a.Id.Value, a.Text, a.IsCorrect)),
                q.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title)));
        });
    }
}
