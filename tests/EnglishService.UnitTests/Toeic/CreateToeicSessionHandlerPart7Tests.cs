using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.UserAggregate;
using EnglishService.UseCases.Toeic.Sessions;

namespace EnglishService.UnitTests.Toeic;

public class CreateToeicSessionHandlerPart7Tests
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

    public CreateToeicSessionHandlerPart7Tests()
    {
        _sessionRepo.AddAsync(Arg.Any<ToeicSession>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<ToeicSession>());
        _handler = new CreateToeicSessionHandler(_questionRepo, _sessionRepo, _part1QuestionRepo, _part1ScoreRepo, _part2QuestionRepo, _part2ScoreRepo, _part6PassageRepo, _part6ScoreRepo, _part7SetRepo, _part7ScoreRepo, _part4TalkRepo, _part4ScoreRepo, _part3ConversationRepo, _part3ScoreRepo);
    }

    private static ToeicPassageSetPart7 CreatePart7SetWithQuestions(
        params (int QuestionId, int CorrectAnswerId, int WrongAnswerId)[] questions)
    {
        var set = new ToeicPassageSetPart7(questions.Length, "explanation");
        foreach (var (questionId, correctAnswerId, wrongAnswerId) in questions)
        {
            var question = new ToeicQuestionPart7(ToeicPassageSetPart7Id.From(1), 0, $"Q{questionId}", null);
            question.GetType().BaseType!.GetProperty("Id")!.SetValue(question, ToeicQuestionPart7Id.From(questionId));

            var correct = new ToeicPart7Answer(ToeicQuestionPart7Id.From(questionId), "correct", true);
            correct.GetType().BaseType!.GetProperty("Id")!.SetValue(correct, ToeicPart7AnswerId.From(correctAnswerId));

            var wrong = new ToeicPart7Answer(ToeicQuestionPart7Id.From(questionId), "wrong", false);
            wrong.GetType().BaseType!.GetProperty("Id")!.SetValue(wrong, ToeicPart7AnswerId.From(wrongAnswerId));

            question.Answers.Add(correct);
            question.Answers.Add(wrong);
            set.Questions.Add(question);
        }

        return set;
    }

    [Fact]
    public async Task Handle_Part7_AllCorrect_SetsCorrectCountAndUpsertsNewScores()
    {
        // Arrange
        var set = CreatePart7SetWithQuestions(
            (QuestionId: 1, CorrectAnswerId: 10, WrongAnswerId: 11),
            (QuestionId: 2, CorrectAnswerId: 20, WrongAnswerId: 21));
        _part7SetRepo.ListAsync(Arg.Any<ToeicPassageSetPart7sByQuestionIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([set]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers:
            [
                new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10),
                new SessionAnswerInput(QuestionId: 2, SelectedAnswerId: 20),
            ],
            Part: "part7");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Part7Answers.Count == 2
                && s.Part7Answers.All(a => a.IsCorrect)
                && s.CorrectCount == 2
                && s.TotalQuestions == 2),
            Arg.Any<CancellationToken>());

        await _part7ScoreRepo.Received(2).AddAsync(
            Arg.Is<UserToeicPart7QuestionScore>(sc => sc.Score == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Part7_AllWrong_ScoreDecremented()
    {
        // Arrange
        var set = CreatePart7SetWithQuestions(
            (QuestionId: 1, CorrectAnswerId: 10, WrongAnswerId: 11));
        _part7SetRepo.ListAsync(Arg.Any<ToeicPassageSetPart7sByQuestionIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([set]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 11)],
            Part: "part7");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Part7Answers.ElementAt(0).IsCorrect == false
                && s.CorrectCount == 0),
            Arg.Any<CancellationToken>());

        await _part7ScoreRepo.Received(1).AddAsync(
            Arg.Is<UserToeicPart7QuestionScore>(sc => sc.Score == -1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Part7_SkippedAnswer_NoScoreRecorded()
    {
        // Arrange
        var set = CreatePart7SetWithQuestions(
            (QuestionId: 1, CorrectAnswerId: 10, WrongAnswerId: 11));
        _part7SetRepo.ListAsync(Arg.Any<ToeicPassageSetPart7sByQuestionIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([set]);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: null)],
            Part: "part7");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.Part7Answers.ElementAt(0).IsCorrect == false
                && s.Part7Answers.ElementAt(0).SelectedAnswerId == null
                && s.CorrectCount == 0),
            Arg.Any<CancellationToken>());

        await _part7ScoreRepo.DidNotReceive().AddAsync(Arg.Any<UserToeicPart7QuestionScore>(), Arg.Any<CancellationToken>());
        await _part7ScoreRepo.DidNotReceive().UpdateAsync(Arg.Any<UserToeicPart7QuestionScore>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Part7_ExistingScore_UpsertsViaUpdateNotAdd()
    {
        // Arrange
        var set = CreatePart7SetWithQuestions(
            (QuestionId: 1, CorrectAnswerId: 10, WrongAnswerId: 11));
        _part7SetRepo.ListAsync(Arg.Any<ToeicPassageSetPart7sByQuestionIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([set]);

        var existingScore = new UserToeicPart7QuestionScore(UserId.From(1), ToeicQuestionPart7Id.From(1));
        _part7ScoreRepo.FirstOrDefaultAsync(Arg.Any<UserToeicPart7QuestionScoreByUserAndQuestionSpec>(), Arg.Any<CancellationToken>())
            .Returns(existingScore);

        var command = new CreateToeicSessionCommand(
            TagIds: [],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part7");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _part7ScoreRepo.DidNotReceive().AddAsync(Arg.Any<UserToeicPart7QuestionScore>(), Arg.Any<CancellationToken>());
        await _part7ScoreRepo.Received(1).UpdateAsync(
            Arg.Is<UserToeicPart7QuestionScore>(sc => sc == existingScore && sc.Score == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Part7_TagsAddedFromTagIds()
    {
        // Arrange
        var set = CreatePart7SetWithQuestions(
            (QuestionId: 1, CorrectAnswerId: 10, WrongAnswerId: 11));
        _part7SetRepo.ListAsync(Arg.Any<ToeicPassageSetPart7sByQuestionIdsSpec>(), Arg.Any<CancellationToken>())
            .Returns([set]);

        var command = new CreateToeicSessionCommand(
            TagIds: [5, 6],
            Answers: [new SessionAnswerInput(QuestionId: 1, SelectedAnswerId: 10)],
            Part: "part7");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _sessionRepo.Received(1).AddAsync(
            Arg.Is<ToeicSession>(s =>
                s.ToeicSessionTags.Count == 2
                && s.ToeicSessionTags.Any(t => t.TagId == TagId.From(5))
                && s.ToeicSessionTags.Any(t => t.TagId == TagId.From(6))),
            Arg.Any<CancellationToken>());
    }
}
