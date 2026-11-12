namespace EnglishService.Core.ToeicAggregate;

public class Part3QuizSessionAnswer
{
  public int Id { get; private set; }
  public ToeicSessionId ToeicSessionId { get; private set; }
  public ToeicQuestionPart3Id ToeicQuestionPart3Id { get; private set; }
  public ToeicPart3AnswerId? SelectedAnswerId { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicQuestionPart3? Question { get; private set; }
  public ToeicPart3Answer? SelectedAnswer { get; private set; }

  private Part3QuizSessionAnswer() { }

  public Part3QuizSessionAnswer(ToeicSessionId sessionId, ToeicQuestionPart3Id questionId, ToeicPart3AnswerId? selectedAnswerId, bool isCorrect)
  {
    ToeicSessionId = sessionId;
    ToeicQuestionPart3Id = questionId;
    SelectedAnswerId = selectedAnswerId;
    IsCorrect = isCorrect;
  }
}
