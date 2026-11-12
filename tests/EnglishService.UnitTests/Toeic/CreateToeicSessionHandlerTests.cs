using EnglishService.UseCases.Toeic.Sessions;

namespace EnglishService.UnitTests.Toeic;

public class CreateToeicSessionHandlerTests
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

    public CreateToeicSessionHandlerTests()
    {
        _sessionRepo.AddAsync(Arg.Any<ToeicSession>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<ToeicSession>());
        _handler = new CreateToeicSessionHandler(_questionRepo, _sessionRepo, _part1QuestionRepo, _part1ScoreRepo, _part2QuestionRepo, _part2ScoreRepo, _part6PassageRepo, _part6ScoreRepo, _part7SetRepo, _part7ScoreRepo, _part4TalkRepo, _part4ScoreRepo, _part3ConversationRepo, _part3ScoreRepo);
    }

    private static ToeicQuestionPart5 CreateQuestionWithAnswers(int questionId, params (int answerId, bool isCorrect)[] answers)
    {
        var question = new ToeicQuestionPart5($"Question {questionId}", null);
        question.GetType().BaseType!.GetProperty("Id")!.SetValue(question, ToeicQuestionPart5Id.From(questionId));

        foreach (var (answerId, isCorrect) in answers)
        {
            var answer = new ToeicAnswer(ToeicQuestionPart5Id.From(questionId), $"Answer {answerId}", isCorrect);
            answer.GetType().BaseType!.GetProperty("Id")!.SetValue(answer, ToeicAnswerId.From(answerId));
            question.Answers.Add(answer);
        }

        return question;
    }

    [Fact]
    public async Task Handle_ComputesIsCorrectPerAnswer()
    {
        // Arrange
        var question = CreateQuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false));

        _questionRepo.ListAsync(Arg.Any<ToeicQuestionPart5sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Answers.Count == 1
                && s.Answers.ElementAt(0).IsCorrect
                && s.Answers.ElementAt(0).SelectedAnswerId == ToeicAnswerId.From(10)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithWrongAnswer_IsCorrectFalse()
    {
        // Arrange
        var question = CreateQuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false));

        _questionRepo.ListAsync(Arg.Any<ToeicQuestionPart5sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 11)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Answers.Count == 1
                && !s.Answers.ElementAt(0).IsCorrect),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNullSelectedAnswer_IsCorrectFalse()
    {
        // Arrange
        var question = CreateQuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false));

        _questionRepo.ListAsync(Arg.Any<ToeicQuestionPart5sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: null)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Answers.Count == 1
                && !s.Answers.ElementAt(0).IsCorrect
                && s.Answers.ElementAt(0).SelectedAnswerId == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SetsCorrectCount_AndTotalQuestions()
    {
        // Arrange
        var q1 = CreateQuestionWithAnswers(questionId: 1,
            (answerId: 10, isCorrect: true),
            (answerId: 11, isCorrect: false));
        var q2 = CreateQuestionWithAnswers(questionId: 2,
            (answerId: 20, isCorrect: false),
            (answerId: 21, isCorrect: true));
        var q3 = CreateQuestionWithAnswers(questionId: 3,
            (answerId: 30, isCorrect: true),
            (answerId: 31, isCorrect: false));

        _questionRepo.ListAsync(Arg.Any<ToeicQuestionPart5sByIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([q1, q2, q3]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers:
            [
                new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10),  // correct
                new SessionAnswerInput(QuestionId: 2, SelectedAnswerId: 20),  // wrong
                new SessionAnswerInput(QuestionId: 3, SelectedAnswerId: 31),  // wrong
            ]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.TotalQuestions == 3
                && s.CorrectCount == 1),
            Arg.Any<CancellationToken>());
    }
}
