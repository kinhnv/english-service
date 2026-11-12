using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using EnglishService.UseCases.Toeic.Sessions;

namespace EnglishService.UnitTests.Toeic;

public class CreateToeicSessionPart2HandlerTests
{
    private readonly IRepository<ToeicQuestionPart5> _questionRepo = Substitute.For<IRepository<ToeicQuestionPart5>>();
    private readonly IRepository<ToeicSession> _sessionRepo = Substitute.For<IRepository<ToeicSession>>();
    private readonly IRepository<ToeicQuestionPart1> _part1QuestionRepo = Substitute.For<IRepository<ToeicQuestionPart1>>();
    private readonly IRepository<UserToeicPart1QuestionScore> _part1ScoreRepo = Substitute.For<IRepository<UserToeicPart1QuestionScore>>();
    private readonly IRepository<ToeicQuestionPart2> _part2QuestionRepo = Substitute.For<IRepository<ToeicQuestionPart2>>();
    private readonly IRepository<UserToeicPart2QuestionScore> _part2ScoreRepo = Substitute.For<IRepository<UserToeicPart2QuestionScore>>();
    private readonly IRepository<ToeicPassagePart6> _part6PassageRepo = Substitute.For<IRepository<ToeicPassagePart6>>();
    private readonly IRepository<UserToeicPart6QuestionScore> _part6ScoreRepo = Substitute.For<IRepository<UserToeicPart6QuestionScore>>();
    private readonly IRepository<ToeicPassageSetPart7> _part7SetRepo = Substitute.For<IRepository<ToeicPassageSetPart7>>();
    private readonly IRepository<UserToeicPart7QuestionScore> _part7ScoreRepo = Substitute.For<IRepository<UserToeicPart7QuestionScore>>();
    private readonly IRepository<ToeicTalkPart4> _part4TalkRepo = Substitute.For<IRepository<ToeicTalkPart4>>();
    private readonly IRepository<UserToeicPart4QuestionScore> _part4ScoreRepo = Substitute.For<IRepository<UserToeicPart4QuestionScore>>();
    private readonly IRepository<ToeicConversationPart3> _part3ConversationRepo = Substitute.For<IRepository<ToeicConversationPart3>>();
    private readonly IRepository<UserToeicPart3QuestionScore> _part3ScoreRepo = Substitute.For<IRepository<UserToeicPart3QuestionScore>>();
    private readonly CreateToeicSessionHandler _handler;

    public CreateToeicSessionPart2HandlerTests()
    {
        _sessionRepo.AddAsync(Arg.Any<ToeicSession>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<ToeicSession>());
        _handler = new CreateToeicSessionHandler(_questionRepo, _sessionRepo, _part1QuestionRepo, _part1ScoreRepo, _part2QuestionRepo, _part2ScoreRepo, _part6PassageRepo, _part6ScoreRepo, _part7SetRepo, _part7ScoreRepo, _part4TalkRepo, _part4ScoreRepo, _part3ConversationRepo, _part3ScoreRepo);
    }

    private static ToeicQuestionPart2 CreatePart2QuestionWithAnswers(int questionId, params (int answerId, bool isCorrect)[] answers)
    {
        var question = new ToeicQuestionPart2("audio.mp3", $"Question {questionId}", null);
        question.GetType().BaseType!.GetProperty("Id")!.SetValue(question, ToeicQuestionPart2Id.From(questionId));

        foreach (var (answerId, isCorrect) in answers)
        {
            var answer = new ToeicPart2Answer(ToeicQuestionPart2Id.From(questionId), $"Answer {answerId}", isCorrect);
            answer.GetType().BaseType!.GetProperty("Id")!.SetValue(answer, ToeicPart2AnswerId.From(answerId));
            question.Answers.Add(answer);
        }

        return question;
    }

    [Fact]
    public async Task Handle_Part2_CorrectAnswer_SetsCorrectCountAndScore()
    {
        // Arrange
        var question = CreatePart2QuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false),
            (answerId: 12, isCorrect: false));

        _part2QuestionRepo.ListAsync(Arg.Any<ToeicQuestionPart2sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part2");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Part2Answers.Count == 1
                && s.Part2Answers.ElementAt(0).IsCorrect
                && s.Part2Answers.ElementAt(0).SelectedAnswerId == ToeicPart2AnswerId.From(10)
                && s.CorrectCount == 1
                && s.TotalQuestions == 1),
            Arg.Any<CancellationToken>());

        await _part2ScoreRepo.Received(1).AddAsync(
            Arg.Is<UserToeicPart2QuestionScore>(sc => sc.Score == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Part2_WrongAnswer_ScoreMinusOne()
    {
        // Arrange
        var question = CreatePart2QuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false),
            (answerId: 12, isCorrect: false));

        _part2QuestionRepo.ListAsync(Arg.Any<ToeicQuestionPart2sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 11)],
            Part: "part2");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Part2Answers.ElementAt(0).IsCorrect == false
                && s.CorrectCount == 0),
            Arg.Any<CancellationToken>());

        await _part2ScoreRepo.Received(1).AddAsync(
            Arg.Is<UserToeicPart2QuestionScore>(sc => sc.Score == -1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Part2_SkippedAnswer_NoScoreRecorded()
    {
        // Arrange
        var question = CreatePart2QuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false),
            (answerId: 12, isCorrect: false));

        _part2QuestionRepo.ListAsync(Arg.Any<ToeicQuestionPart2sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: null)],
            Part: "part2");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Part2Answers.ElementAt(0).IsCorrect == false
                && s.Part2Answers.ElementAt(0).SelectedAnswerId == null
                && s.CorrectCount == 0),
            Arg.Any<CancellationToken>());

        await _part2ScoreRepo.DidNotReceive().AddAsync(Arg.Any<UserToeicPart2QuestionScore>(), Arg.Any<CancellationToken>());
        await _part2ScoreRepo.DidNotReceive().UpdateAsync(Arg.Any<UserToeicPart2QuestionScore>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Part2_SelectedAnswerNotAmongQuestionAnswers_TreatedAsWrong()
    {
        // Arrange
        var question = CreatePart2QuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false),
            (answerId: 12, isCorrect: false));

        _part2QuestionRepo.ListAsync(Arg.Any<ToeicQuestionPart2sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 99)],
            Part: "part2");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Part2Answers.ElementAt(0).IsCorrect == false
                && s.Part2Answers.ElementAt(0).SelectedAnswerId == ToeicPart2AnswerId.From(99)
                && s.CorrectCount == 0),
            Arg.Any<CancellationToken>());

        await _part2ScoreRepo.Received(1).AddAsync(
            Arg.Is<UserToeicPart2QuestionScore>(sc => sc.Score == -1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Part2_ExistingScore_UpsertsViaUpdateNotAdd()
    {
        // Arrange
        var question = CreatePart2QuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false),
            (answerId: 12, isCorrect: false));

        _part2QuestionRepo.ListAsync(Arg.Any<ToeicQuestionPart2sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([question]);

        var existingScore = new UserToeicPart2QuestionScore(UserId.From(1), ToeicQuestionPart2Id.From(1));
        _part2ScoreRepo.FirstOrDefaultAsync(Arg.Any<UserToeicPart2QuestionScoreByUserAndQuestionSpec>(), Arg.Any<CancellationToken>())
            .Returns(existingScore);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part2");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _part2ScoreRepo.DidNotReceive().AddAsync(Arg.Any<UserToeicPart2QuestionScore>(), Arg.Any<CancellationToken>());
        await _part2ScoreRepo.Received(1).UpdateAsync(
            Arg.Is<UserToeicPart2QuestionScore>(sc => sc == existingScore && sc.Score == 1),
            Arg.Any<CancellationToken>());
    }
}
