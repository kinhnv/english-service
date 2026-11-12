using Moq;
using EnglishService.UseCases.Toeic.Sessions;

namespace EnglishService.UnitTests.Toeic.Sessions;

public class CreateToeicSessionHandlerTests
{
    private readonly Mock<IRepository<ToeicQuestionPart5>> _questionRepo = new();
    private readonly Mock<IRepository<ToeicSession>> _sessionRepo = new();
    private readonly Mock<IRepository<ToeicQuestionPart1>> _part1QuestionRepo = new();
    private readonly Mock<IRepository<UserToeicPart1QuestionScore>> _part1ScoreRepo = new();
    private readonly Mock<IRepository<ToeicQuestionPart2>> _part2QuestionRepo = new();
    private readonly Mock<IRepository<UserToeicPart2QuestionScore>> _part2ScoreRepo = new();
    private readonly Mock<IRepository<ToeicPassagePart6>> _part6PassageRepo = new();
    private readonly Mock<IRepository<UserToeicPart6QuestionScore>> _part6ScoreRepo = new();
    private readonly Mock<IRepository<ToeicPassageSetPart7>> _part7SetRepo = new();
    private readonly Mock<IRepository<UserToeicPart7QuestionScore>> _part7ScoreRepo = new();
    private readonly Mock<IRepository<ToeicTalkPart4>> _part4TalkRepo = new();
    private readonly Mock<IRepository<UserToeicPart4QuestionScore>> _part4ScoreRepo = new();
    private readonly Mock<IRepository<ToeicConversationPart3>> _part3ConversationRepo = new();
    private readonly Mock<IRepository<UserToeicPart3QuestionScore>> _part3ScoreRepo = new();
    private readonly CreateToeicSessionHandler _handler;

    public CreateToeicSessionHandlerTests()
    {
        _handler = new CreateToeicSessionHandler(
            _questionRepo.Object, _sessionRepo.Object,
            _part1QuestionRepo.Object, _part1ScoreRepo.Object,
            _part2QuestionRepo.Object, _part2ScoreRepo.Object,
            _part6PassageRepo.Object, _part6ScoreRepo.Object,
            _part7SetRepo.Object, _part7ScoreRepo.Object,
            _part4TalkRepo.Object, _part4ScoreRepo.Object,
            _part3ConversationRepo.Object, _part3ScoreRepo.Object);
    }

    private static ToeicQuestionPart1 CreatePart1Question(int questionId, params (int answerId, string text, bool isCorrect)[] answers)
    {
        var question = new ToeicQuestionPart1(
            $"https://img.url/{questionId}.jpg",
            $"https://audio.url/{questionId}.mp3",
            null);
        typeof(ToeicQuestionPart1).BaseType!
            .GetProperty("Id")!.SetValue(question, ToeicQuestionPart1Id.From(questionId));

        foreach (var (answerId, text, isCorrect) in answers)
        {
            var answer = new ToeicPart1Answer(ToeicQuestionPart1Id.From(questionId), text, isCorrect);
            typeof(ToeicPart1Answer).BaseType!
                .GetProperty("Id")!.SetValue(answer, ToeicPart1AnswerId.From(answerId));
            question.Answers.Add(answer);
        }

        return question;
    }

    private static ToeicQuestionPart5 CreatePart5Question(int questionId, params (int answerId, bool isCorrect)[] answers)
    {
        var question = new ToeicQuestionPart5($"Question {questionId}", null);
        typeof(ToeicQuestionPart5).BaseType!
            .GetProperty("Id")!.SetValue(question, ToeicQuestionPart5Id.From(questionId));

        foreach (var (answerId, isCorrect) in answers)
        {
            var answer = new ToeicAnswer(ToeicQuestionPart5Id.From(questionId), $"Answer {answerId}", isCorrect);
            typeof(ToeicAnswer).BaseType!
                .GetProperty("Id")!.SetValue(answer, ToeicAnswerId.From(answerId));
            question.Answers.Add(answer);
        }

        return question;
    }

    [Fact]
    public async Task Handle_Part5WithCorrectAnswer_ToeicSessionAnswerIsCorrectAndPartIsPart5()
    {
        // Arrange
        var question = CreatePart5Question(1, (10, true), (11, false));
        _questionRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicQuestionPart5sByIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part5");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.Part == ToeicPart.Part5
                && s.Answers.Count == 1
                && s.Answers.ElementAt(0).IsCorrect),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Part1WithCorrectAnswer_Part1AnswerIsCorrectAndScoreAdded()
    {
        // Arrange
        var question = CreatePart1Question(1,
            (10, "A", true), (11, "B", false), (12, "C", false), (13, "D", false));
        _part1QuestionRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicQuestionPart1sByIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([question]);
        _part1ScoreRepo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<UserToeicPart1QuestionScoreByUserAndQuestionSpec>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserToeicPart1QuestionScore?)null);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.Part == ToeicPart.Part1
                && s.Part1Answers.Count == 1
                && s.Part1Answers.ElementAt(0).IsCorrect),
            It.IsAny<CancellationToken>()), Times.Once);
        _part1ScoreRepo.Verify(r => r.AddAsync(
            It.Is<UserToeicPart1QuestionScore>(s => s.Score == 1),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Part1WithWrongAnswer_Part1AnswerIsIncorrectAndScoreDecremented()
    {
        // Arrange
        var question = CreatePart1Question(1,
            (10, "A", true), (11, "B", false), (12, "C", false), (13, "D", false));
        _part1QuestionRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicQuestionPart1sByIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([question]);
        _part1ScoreRepo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<UserToeicPart1QuestionScoreByUserAndQuestionSpec>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserToeicPart1QuestionScore?)null);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 11)],
            Part: "part1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.Part1Answers.Count == 1
                && !s.Part1Answers.ElementAt(0).IsCorrect),
            It.IsAny<CancellationToken>()), Times.Once);
        _part1ScoreRepo.Verify(r => r.AddAsync(
            It.Is<UserToeicPart1QuestionScore>(s => s.Score == -1),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Part1WithSkippedAnswer_IsCorrectFalseAndScoreNotSaved()
    {
        // Arrange
        var question = CreatePart1Question(1,
            (10, "A", true), (11, "B", false), (12, "C", false), (13, "D", false));
        _part1QuestionRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicQuestionPart1sByIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([question]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: null)],
            Part: "part1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.Part1Answers.Count == 1
                && !s.Part1Answers.ElementAt(0).IsCorrect
                && s.Part1Answers.ElementAt(0).SelectedAnswerId == null),
            It.IsAny<CancellationToken>()), Times.Once);
        _part1ScoreRepo.Verify(r => r.AddAsync(
            It.IsAny<UserToeicPart1QuestionScore>(), It.IsAny<CancellationToken>()), Times.Never);
        _part1ScoreRepo.Verify(r => r.UpdateAsync(
            It.IsAny<UserToeicPart1QuestionScore>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Part1CorrectAnswerWithExistingScore_CallsUpdateAsync()
    {
        // Arrange
        var question = CreatePart1Question(1,
            (10, "A", true), (11, "B", false), (12, "C", false), (13, "D", false));
        _part1QuestionRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicQuestionPart1sByIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([question]);

        var existingScore = new UserToeicPart1QuestionScore(UserId.From(1), ToeicQuestionPart1Id.From(1));
        _part1ScoreRepo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<UserToeicPart1QuestionScoreByUserAndQuestionSpec>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingScore);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _part1ScoreRepo.Verify(r => r.UpdateAsync(
            It.Is<UserToeicPart1QuestionScore>(s => s.Score == 1),
            It.IsAny<CancellationToken>()), Times.Once);
        _part1ScoreRepo.Verify(r => r.AddAsync(
            It.IsAny<UserToeicPart1QuestionScore>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Part1CorrectAnswerWithoutExistingScore_CallsAddAsync()
    {
        // Arrange
        var question = CreatePart1Question(1,
            (10, "A", true), (11, "B", false), (12, "C", false), (13, "D", false));
        _part1QuestionRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicQuestionPart1sByIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([question]);
        _part1ScoreRepo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<UserToeicPart1QuestionScoreByUserAndQuestionSpec>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserToeicPart1QuestionScore?)null);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _part1ScoreRepo.Verify(r => r.AddAsync(
            It.Is<UserToeicPart1QuestionScore>(s => s.Score == 1),
            It.IsAny<CancellationToken>()), Times.Once);
        _part1ScoreRepo.Verify(r => r.UpdateAsync(
            It.IsAny<UserToeicPart1QuestionScore>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---- Part 6 tests ----

    private static ToeicPassagePart6 CreatePart6Passage(int questionId, params (int answerId, bool isCorrect)[] answers)
    {
        var passage = new ToeicPassagePart6(null, "Passage text", null);
        typeof(ToeicPassagePart6).BaseType!
            .GetProperty("Id")!.SetValue(passage, ToeicPassagePart6Id.From(1));

        var question = new ToeicQuestionPart6(ToeicPassagePart6Id.From(1), 1, null);
        typeof(ToeicQuestionPart6).BaseType!
            .GetProperty("Id")!.SetValue(question, ToeicQuestionPart6Id.From(questionId));

        foreach (var (answerId, isCorrect) in answers)
        {
            var answer = new ToeicPart6Answer(ToeicQuestionPart6Id.From(questionId), $"Answer {answerId}", isCorrect);
            typeof(ToeicPart6Answer).BaseType!
                .GetProperty("Id")!.SetValue(answer, ToeicPart6AnswerId.From(answerId));
            question.Answers.Add(answer);
        }

        passage.Questions.Add(question);
        return passage;
    }

    [Fact]
    public async Task Handle_Part6WithCorrectAnswer_AnswerIsCorrectAndScorePlusOne()
    {
        // Arrange
        var passage = CreatePart6Passage(1, (10, true), (11, false));
        _part6PassageRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicPassagePart6sByQuestionIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([passage]);
        _part6ScoreRepo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<UserToeicPart6QuestionScoreByUserAndQuestionSpec>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserToeicPart6QuestionScore?)null);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part6");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.Part == ToeicPart.Part6
                && s.Part6Answers.Count == 1
                && s.Part6Answers.ElementAt(0).IsCorrect),
            It.IsAny<CancellationToken>()), Times.Once);
        _part6ScoreRepo.Verify(r => r.AddAsync(
            It.Is<UserToeicPart6QuestionScore>(s => s.Score == 1),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Part6WithWrongAnswer_AnswerIsIncorrectAndScoreMinusOne()
    {
        // Arrange
        var passage = CreatePart6Passage(1, (10, true), (11, false));
        _part6PassageRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicPassagePart6sByQuestionIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([passage]);
        _part6ScoreRepo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<UserToeicPart6QuestionScoreByUserAndQuestionSpec>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserToeicPart6QuestionScore?)null);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 11)],
            Part: "part6");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.Part6Answers.Count == 1
                && !s.Part6Answers.ElementAt(0).IsCorrect),
            It.IsAny<CancellationToken>()), Times.Once);
        _part6ScoreRepo.Verify(r => r.AddAsync(
            It.Is<UserToeicPart6QuestionScore>(s => s.Score == -1),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Part6WithSkippedAnswer_IsCorrectFalseAndScoreNotSaved()
    {
        // Arrange
        var passage = CreatePart6Passage(1, (10, true), (11, false));
        _part6PassageRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicPassagePart6sByQuestionIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([passage]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: null)],
            Part: "part6");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.Part6Answers.Count == 1
                && !s.Part6Answers.ElementAt(0).IsCorrect
                && s.Part6Answers.ElementAt(0).SelectedAnswerId == null),
            It.IsAny<CancellationToken>()), Times.Once);
        _part6ScoreRepo.Verify(r => r.AddAsync(
            It.IsAny<UserToeicPart6QuestionScore>(), It.IsAny<CancellationToken>()), Times.Never);
        _part6ScoreRepo.Verify(r => r.UpdateAsync(
            It.IsAny<UserToeicPart6QuestionScore>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Part6WithMixedAnswers_CorrectCountMatches()
    {
        // Arrange
        var passage1 = CreatePart6Passage(1, (10, true), (11, false));
        var passage2 = CreatePart6Passage(2, (20, false), (21, true));
        var passage3 = CreatePart6Passage(3, (30, true), (31, false));
        _part6PassageRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicPassagePart6sByQuestionIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([passage1, passage2, passage3]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [
                new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10),  // correct
                new SessionAnswerInput(QuestionId: 2, SelectedAnswerId: 20),  // wrong
                new SessionAnswerInput(QuestionId: 3, SelectedAnswerId: 30),  // correct
            ],
            Part: "part6");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.CorrectCount == 2
                && s.TotalQuestions == 3
                && s.Part6Answers.Count == 3
                && s.Part6Answers.ElementAt(0).IsCorrect
                && !s.Part6Answers.ElementAt(1).IsCorrect
                && s.Part6Answers.ElementAt(2).IsCorrect),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // ---- Part 3 tests ----
    // Regression coverage for the dispatch switch in CreateToeicSessionCommand.Handle, which
    // previously had no Part3 branch and silently fell through to HandlePart1 — causing every
    // Part3 (Conversations) session submission to fail with an FK violation on save.

    private static ToeicConversationPart3 CreatePart3Conversation(int questionId, params (int answerId, bool isCorrect)[] answers)
    {
        var conversation = new ToeicConversationPart3(null, "Conversation text", null);
        typeof(ToeicConversationPart3).BaseType!
            .GetProperty("Id")!.SetValue(conversation, ToeicConversationPart3Id.From(1));

        var question = new ToeicQuestionPart3(ToeicConversationPart3Id.From(1), 1, "Question text", null);
        typeof(ToeicQuestionPart3).BaseType!
            .GetProperty("Id")!.SetValue(question, ToeicQuestionPart3Id.From(questionId));

        foreach (var (answerId, isCorrect) in answers)
        {
            var answer = new ToeicPart3Answer(ToeicQuestionPart3Id.From(questionId), $"Answer {answerId}", isCorrect);
            typeof(ToeicPart3Answer).BaseType!
                .GetProperty("Id")!.SetValue(answer, ToeicPart3AnswerId.From(answerId));
            question.Answers.Add(answer);
        }

        conversation.Questions.Add(question);
        return conversation;
    }

    [Fact]
    public async Task Handle_Part3WithCorrectAnswer_SessionIsPart3AndAnswerIsCorrect()
    {
        // Arrange
        var conversation = CreatePart3Conversation(1, (10, true), (11, false));
        _part3ConversationRepo.Setup(r => r.ListAsync(
            It.IsAny<ToeicConversationPart3sByQuestionIdsSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([conversation]);
        _part3ScoreRepo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<UserToeicPart3QuestionScoreByUserAndQuestionSpec>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserToeicPart3QuestionScore?)null);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part3");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _sessionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicSession>(s =>
                s.Part == ToeicPart.Part3
                && s.Part3Answers.Count == 1
                && s.Part3Answers.ElementAt(0).IsCorrect
                // Confirms the answer was NOT routed through Part1's ID space (the pre-fix bug).
                && s.Part1Answers.Count == 0),
            It.IsAny<CancellationToken>()), Times.Once);
        _part3ScoreRepo.Verify(r => r.AddAsync(
            It.Is<UserToeicPart3QuestionScore>(s => s.Score == 1),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
