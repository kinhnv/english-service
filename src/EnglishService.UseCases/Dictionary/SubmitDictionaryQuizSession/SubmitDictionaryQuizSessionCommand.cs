using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.UseCases.Dictionary;

public record SubmitQuizAnswerItem(int WordId, bool IsCorrect, string Mode);

public record SubmitDictionaryQuizSessionCommand(IReadOnlyList<SubmitQuizAnswerItem> Answers)
    : ICommand<Result<DictionaryQuizSessionId>>;

public class SubmitDictionaryQuizSessionHandler(
    IRepository<DictionaryQuizSession> _sessionRepo,
    ICurrentUserService _currentUserService,
    DbContext _db,
    IDictionaryQuizSessionPublisher _publisher)
    : ICommandHandler<SubmitDictionaryQuizSessionCommand, Result<DictionaryQuizSessionId>>
{
    public async ValueTask<Result<DictionaryQuizSessionId>> Handle(
        SubmitDictionaryQuizSessionCommand command, CancellationToken ct)
    {
        var userId = await _currentUserService.GetCurrentUserIdAsync(ct);
        var totalQuestions = command.Answers.Count;
        var correctCount = command.Answers.Count(a => a.IsCorrect);

        var session = new DictionaryQuizSession(
            DateTime.UtcNow.AddHours(7),
            totalQuestions,
            correctCount,
            userId);

        await _sessionRepo.AddAsync(session, ct);

        foreach (var answer in command.Answers)
        {
            var wordId = DictionaryWordId.From(answer.WordId);
            var mode = DictionaryQuizMode.FromName(answer.Mode);
            session.AddAnswer(wordId, answer.IsCorrect, mode);
        }

        await _sessionRepo.UpdateAsync(session, ct);

        var wordIds = command.Answers.Select(a => DictionaryWordId.From(a.WordId)).ToList();
        var existingScores = await _db.Set<UserDictionaryWordScore>()
            .Where(s => s.UserId == userId && wordIds.Contains(s.DictionaryWordId))
            .ToListAsync(ct);

        foreach (var answer in command.Answers)
        {
            var wordId = DictionaryWordId.From(answer.WordId);
            var scoreEntry = existingScores.FirstOrDefault(s => s.DictionaryWordId == wordId);
            if (scoreEntry is null)
            {
                scoreEntry = new UserDictionaryWordScore(userId, wordId);
                _db.Set<UserDictionaryWordScore>().Add(scoreEntry);
            }
            scoreEntry.UpdateScore(answer.IsCorrect ? 1 : -1);
        }
        await _db.SaveChangesAsync(ct);
        _publisher.Publish(session);

        return Result<DictionaryQuizSessionId>.Success(session.Id);
    }
}
