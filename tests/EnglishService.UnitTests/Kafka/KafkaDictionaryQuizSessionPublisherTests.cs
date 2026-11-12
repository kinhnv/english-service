using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Infrastructure.Kafka;

namespace EnglishService.UnitTests.Kafka;

public class KafkaDictionaryQuizSessionPublisherTests
{
    [Fact]
    public void ToScore_IsCorrectMinusWrong()
    {
        var session = new DictionaryQuizSession(new DateTime(2026, 11, 13, 8, 30, 0), totalQuestions: 10, correctCount: 7, UserId.From(3));
        session.Id = DictionaryQuizSessionId.From(9);

        var score = KafkaDictionaryQuizSessionPublisher.ToScore(session);

        score.Id.ShouldBe(9);
        score.UserId.ShouldBe(3);
        score.Score.ShouldBe(4); // 7 correct (+7) - 3 wrong (-3)
        score.StartedAt.ShouldBe("2026-11-13T08:30:00.0000000");
    }
}
