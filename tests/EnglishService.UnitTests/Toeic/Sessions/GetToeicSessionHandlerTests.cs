using Moq;
using Shouldly;
using EnglishService.UseCases.Toeic.Sessions;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Core.UserAggregate;

namespace EnglishService.UnitTests.Toeic.Sessions;

public class GetToeicSessionHandlerTests
{
    private readonly Mock<IReadRepository<ToeicSession>> _repo = new();
    private readonly Mock<IReadRepository<UserToeicPart6QuestionScore>> _scoreRepo = new();
    private readonly Mock<IReadRepository<UserToeicPart7QuestionScore>> _part7ScoreRepo = new();
    private readonly Mock<IReadRepository<UserToeicPart4QuestionScore>> _part4ScoreRepo = new();
    private readonly GetToeicSessionHandler _handler;

    public GetToeicSessionHandlerTests()
    {
        _handler = new GetToeicSessionHandler(_repo.Object, _scoreRepo.Object, _part7ScoreRepo.Object, _part4ScoreRepo.Object);
    }

    [Fact]
    public async Task Handle_Part5Session_ReturnsPart5AnswersWithTextAndNullImageUrl()
    {
        // Arrange
        var question = CreatePart5Question(1, "What is the capital of Vietnam?", null, (10, "Hanoi", true));
        var sessionAnswer = CreatePart5SessionAnswer(question, ToeicAnswerId.From(10), true);
        var session = CreateSession(1, 1, 1, 1, ToeicPart.Part5);
        session.Answers.Add(sessionAnswer);

        _repo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicSessionByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        // Act
        var result = await _handler.Handle(new GetToeicSessionQuery(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Part.ShouldBe("part5");
        var answerDto = result.Value.Answers.First();
        answerDto.Question.ShouldNotBeNull();
        answerDto.Question.Text.ShouldNotBeNullOrEmpty();
        answerDto.ImageUrl.ShouldBeNull();
        answerDto.AudioUrl.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_Part1Session_ReturnsAnswersWithImageUrlAudioUrlAndTranscript()
    {
        // Arrange
        var question = CreatePart1Question(1, "https://img.url/1.jpg", "https://audio.url/1.mp3", null);
        var answer = CreatePart1Answer(10, question.Id, "The man is reading a book.", true);
        question.Answers.Add(answer);
        var sessionAnswer = CreatePart1SessionAnswer(1, question, ToeicPart1AnswerId.From(10), true);
        var session = CreateSession(1, 1, 1, 1, ToeicPart.Part1);
        session.Part1Answers.Add(sessionAnswer);

        _repo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicSessionByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        // Act
        var result = await _handler.Handle(new GetToeicSessionQuery(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Part.ShouldBe("part1");
        var answerDto = result.Value.Answers.First();
        answerDto.ImageUrl.ShouldNotBeNull();
        answerDto.AudioUrl.ShouldNotBeNull();
        answerDto.Part1Answers.ShouldNotBeNull();
        answerDto.Part1Answers.First().Text.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Handle_SessionNotFound_ReturnsNotFound()
    {
        // Arrange
        _repo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicSessionByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ToeicSession?)null);

        // Act
        var result = await _handler.Handle(new GetToeicSessionQuery(999), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_Part1AnswerWithSelectedAnswer_HasSelectedAnswerIdAndIsCorrect()
    {
        // Arrange
        var question = CreatePart1Question(1, "https://img.url/1.jpg", "https://audio.url/1.mp3", null);
        var correctAnswer = CreatePart1Answer(10, question.Id, "The correct answer.", true);
        var wrongAnswer = CreatePart1Answer(11, question.Id, "Wrong answer.", false);
        question.Answers.Add(correctAnswer);
        question.Answers.Add(wrongAnswer);
        var sessionAnswer = CreatePart1SessionAnswer(1, question, ToeicPart1AnswerId.From(10), true);
        var session = CreateSession(1, 1, 1, 1, ToeicPart.Part1);
        session.Part1Answers.Add(sessionAnswer);

        _repo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicSessionByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        // Act
        var result = await _handler.Handle(new GetToeicSessionQuery(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var answerDto = result.Value.Answers.First();
        answerDto.SelectedAnswerId.ShouldNotBeNull();
        answerDto.IsCorrect.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_Part1Session_AnswerKnowledgeTopics_ContainsExpectedTopics()
    {
        // Arrange
        var topic1 = CreateKnowledgeTopic(1, "Vocabulary");
        var topic2 = CreateKnowledgeTopic(2, "Grammar");
        var link1 = new ToeicPart1Knowledge(KnowledgeTopicId.From(1));
        typeof(ToeicPart1Knowledge).GetProperty("KnowledgeTopic")!.SetValue(link1, topic1);
        var link2 = new ToeicPart1Knowledge(KnowledgeTopicId.From(2));
        typeof(ToeicPart1Knowledge).GetProperty("KnowledgeTopic")!.SetValue(link2, topic2);

        var question = CreatePart1Question(1, "https://img.url/1.jpg", "https://audio.url/1.mp3", null);
        question.KnowledgeLinks.Add(link1);
        question.KnowledgeLinks.Add(link2);

        var correctAnswer = CreatePart1Answer(10, question.Id, "The correct answer.", true);
        question.Answers.Add(correctAnswer);
        var sessionAnswer = CreatePart1SessionAnswer(1, question, ToeicPart1AnswerId.From(10), true);
        var session = CreateSession(1, 1, 1, 1, ToeicPart.Part1);
        session.Part1Answers.Add(sessionAnswer);

        _repo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicSessionByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        // Act
        var result = await _handler.Handle(new GetToeicSessionQuery(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var answerDto = result.Value.Answers.First();
        answerDto.KnowledgeTopics.ShouldNotBeNull();
        answerDto.KnowledgeTopics.Count().ShouldBe(2);
        answerDto.KnowledgeTopics.ShouldContain(k => k.Id == 1 && k.Title == "Vocabulary");
        answerDto.KnowledgeTopics.ShouldContain(k => k.Id == 2 && k.Title == "Grammar");
    }

    [Fact]
    public async Task Handle_Part5Session_AnswerKnowledgeTopics_ContainsExpectedTopics()
    {
        // Arrange
        var topic = CreateKnowledgeTopic(5, "Reading Comprehension");
        var link = new ToeicQuestionPart5Knowledge(KnowledgeTopicId.From(5));
        typeof(ToeicQuestionPart5Knowledge).GetProperty("KnowledgeTopic")!.SetValue(link, topic);

        var question = CreatePart5Question(1, "What is the capital?", null, (10, "Hanoi", true));
        question.KnowledgeLinks.Add(link);

        var sessionAnswer = CreatePart5SessionAnswer(question, ToeicAnswerId.From(10), true);
        var session = CreateSession(1, 1, 1, 1, ToeicPart.Part5);
        session.Answers.Add(sessionAnswer);

        _repo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicSessionByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        // Act
        var result = await _handler.Handle(new GetToeicSessionQuery(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var answerDto = result.Value.Answers.First();
        answerDto.KnowledgeTopics.ShouldNotBeNull();
        answerDto.KnowledgeTopics.Count().ShouldBe(1);
        answerDto.KnowledgeTopics.ShouldContain(k => k.Id == 5 && k.Title == "Reading Comprehension");
    }

    [Fact]
    public async Task Handle_AnswerWithoutKnowledgeLinks_KnowledgeTopicsIsEmpty()
    {
        // Arrange
        var question = CreatePart5Question(1, "What is the capital?", null, (10, "Hanoi", true));
        var sessionAnswer = CreatePart5SessionAnswer(question, ToeicAnswerId.From(10), true);
        var session = CreateSession(1, 1, 1, 1, ToeicPart.Part5);
        session.Answers.Add(sessionAnswer);

        _repo.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicSessionByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        // Act
        var result = await _handler.Handle(new GetToeicSessionQuery(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var answerDto = result.Value.Answers.First();
        answerDto.KnowledgeTopics.ShouldNotBeNull();
        answerDto.KnowledgeTopics.ShouldBeEmpty();
    }

    private static KnowledgeTopic CreateKnowledgeTopic(int id, string title)
    {
        return new KnowledgeTopic(KnowledgeTopicId.From(id), title);
    }

    private static ToeicSession CreateSession(int id, int userId, int totalQuestions, int correctCount, ToeicPart part)
    {
        var session = new ToeicSession(UserId.From(userId), totalQuestions, correctCount, part);
        typeof(ToeicSession).BaseType!
            .GetProperty("Id")!.SetValue(session, ToeicSessionId.From(id));
        return session;
    }

    private static ToeicSessionAnswer CreatePart5SessionAnswer(
        ToeicQuestionPart5 question, ToeicAnswerId? selectedAnswerId, bool isCorrect)
    {
        var answer = new ToeicSessionAnswer(question.Id, selectedAnswerId, isCorrect);
        typeof(ToeicSessionAnswer).GetProperty("Question")!
            .SetValue(answer, question);
        return answer;
    }

    private static Part1ToeicSessionAnswer CreatePart1SessionAnswer(
        int sessionId, ToeicQuestionPart1 question, ToeicPart1AnswerId? selectedAnswerId, bool isCorrect)
    {
        var answer = new Part1ToeicSessionAnswer(ToeicSessionId.From(sessionId), question.Id, selectedAnswerId, isCorrect);
        typeof(Part1ToeicSessionAnswer).GetProperty("Question")!
            .SetValue(answer, question);
        return answer;
    }

    private static ToeicQuestionPart5 CreatePart5Question(int id, string text, string? explanation, params (int answerId, string text, bool isCorrect)[] answers)
    {
        var question = new ToeicQuestionPart5(text, explanation);
        typeof(ToeicQuestionPart5).BaseType!
            .GetProperty("Id")!.SetValue(question, ToeicQuestionPart5Id.From(id));
        foreach (var (answerId, answerText, isCorrect) in answers)
        {
            var toeicAnswer = new ToeicAnswer(ToeicQuestionPart5Id.From(id), answerText, isCorrect);
            typeof(ToeicAnswer).BaseType!
                .GetProperty("Id")!.SetValue(toeicAnswer, ToeicAnswerId.From(answerId));
            question.Answers.Add(toeicAnswer);
        }
        return question;
    }

    private static ToeicQuestionPart1 CreatePart1Question(int id, string imageUrl, string audioUrl, string? explanation)
    {
        var question = new ToeicQuestionPart1(imageUrl, audioUrl, explanation);
        typeof(ToeicQuestionPart1).BaseType!
            .GetProperty("Id")!.SetValue(question, ToeicQuestionPart1Id.From(id));
        return question;
    }

    private static ToeicPart1Answer CreatePart1Answer(int id, ToeicQuestionPart1Id questionId, string text, bool isCorrect)
    {
        var answer = new ToeicPart1Answer(questionId, text, isCorrect);
        typeof(ToeicPart1Answer).BaseType!
            .GetProperty("Id")!.SetValue(answer, ToeicPart1AnswerId.From(id));
        return answer;
    }
}
