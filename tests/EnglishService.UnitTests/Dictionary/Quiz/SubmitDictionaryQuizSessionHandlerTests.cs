using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.UseCases.Dictionary;

namespace EnglishService.UnitTests.Dictionary.Quiz;

public class SubmitDictionaryQuizSessionHandlerTests
{
    private readonly IRepository<DictionaryQuizSession> _sessionRepo;
    private readonly ICurrentUserService _currentUserService;
    private readonly UserId _userId = UserId.From(1);
    private readonly IDictionaryQuizSessionPublisher _publisher = Substitute.For<IDictionaryQuizSessionPublisher>();

    public SubmitDictionaryQuizSessionHandlerTests()
    {
        _sessionRepo = Substitute.For<IRepository<DictionaryQuizSession>>();
        _sessionRepo.AddAsync(Arg.Any<DictionaryQuizSession>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<DictionaryQuizSession>());

        _currentUserService = Substitute.For<ICurrentUserService>();
        _currentUserService.GetCurrentUserIdAsync(Arg.Any<CancellationToken>()).Returns(_userId);
    }

    private static AppDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private SubmitDictionaryQuizSessionHandler CreateHandler(AppDbContext? db = null) =>
        new(_sessionRepo, _currentUserService, db ?? CreateDbContext(), _publisher);

    [Fact]
    public async Task Handle_AllCorrectAnswers_SetsCorrectCount()
    {
        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: true, Mode: "multiple_choice"),
            new SubmitQuizAnswerItem(WordId: 2, IsCorrect: true, Mode: "multiple_choice"),
        ]);

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<DictionaryQuizSession>(s => s.TotalQuestions == 2 && s.CorrectCount == 2),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PublishesSessionScore()
    {
        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: true, Mode: "multiple_choice"),
        ]);

        await CreateHandler().Handle(command, CancellationToken.None);

        _publisher.Received(1).Publish(Arg.Is<DictionaryQuizSession>(s => s.UserId == _userId && s.CorrectCount == 1));
    }

    [Fact]
    public async Task Handle_AllWrongAnswers_SetsCorrectCountZero()
    {
        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: false, Mode: "multiple_choice"),
            new SubmitQuizAnswerItem(WordId: 2, IsCorrect: false, Mode: "multiple_choice"),
        ]);

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<DictionaryQuizSession>(s => s.TotalQuestions == 2 && s.CorrectCount == 0),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MixCorrectAndWrong_SetsCorrectCount()
    {
        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: true, Mode: "multiple_choice"),
            new SubmitQuizAnswerItem(WordId: 2, IsCorrect: false, Mode: "dictation"),
        ]);

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<DictionaryQuizSession>(s => s.TotalQuestions == 2 && s.CorrectCount == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSessionId()
    {
        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: true, Mode: "multiple_choice"),
        ]);

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBeOfType<DictionaryQuizSessionId>();
        await _sessionRepo.Received(1).AddAsync(Arg.Any<DictionaryQuizSession>(), Arg.Any<CancellationToken>());
        await _sessionRepo.Received(1).UpdateAsync(Arg.Any<DictionaryQuizSession>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CorrectAnswer_IncrementsWordScore()
    {
        var db = CreateDbContext();
        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: true, Mode: "multiple_choice"),
        ]);

        await CreateHandler(db).Handle(command, CancellationToken.None);

        var score = db.UserDictionaryWordScores.Single();
        score.UserId.ShouldBe(_userId);
        score.Score.ShouldBe(1);
    }

    [Fact]
    public async Task Handle_WrongAnswer_ScoreDoesNotGoBelowZero()
    {
        var db = CreateDbContext();
        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: false, Mode: "multiple_choice"),
        ]);

        await CreateHandler(db).Handle(command, CancellationToken.None);

        var score = db.UserDictionaryWordScores.Single();
        score.Score.ShouldBe(0);
    }

    [Fact]
    public async Task Handle_ExistingScore_UpdatesScore()
    {
        var db = CreateDbContext();
        var wordId = DictionaryWordId.From(1);
        var existingScore = new UserDictionaryWordScore(_userId, wordId);
        existingScore.UpdateScore(3);
        db.UserDictionaryWordScores.Add(existingScore);
        await db.SaveChangesAsync();

        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: true, Mode: "multiple_choice"),
        ]);

        await CreateHandler(db).Handle(command, CancellationToken.None);

        db.ChangeTracker.Clear();
        var score = db.UserDictionaryWordScores.Single();
        score.Score.ShouldBe(4);
    }

    [Fact]
    public async Task Handle_UsesCurrentUserId_NotHardcoded()
    {
        var otherUserId = UserId.From(99);
        _currentUserService.GetCurrentUserIdAsync(Arg.Any<CancellationToken>()).Returns(otherUserId);

        var db = CreateDbContext();
        var command = new SubmitDictionaryQuizSessionCommand([
            new SubmitQuizAnswerItem(WordId: 1, IsCorrect: true, Mode: "multiple_choice"),
        ]);

        await CreateHandler(db).Handle(command, CancellationToken.None);

        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<DictionaryQuizSession>(s => s.UserId == otherUserId),
            Arg.Any<CancellationToken>());
        db.UserDictionaryWordScores.Single().UserId.ShouldBe(otherUserId);
    }
}
