namespace EnglishService.Core.ToeicAggregate;

public class Part4QuizSessionAnswer
{
  public int Id { get; private set; }
  public ToeicSessionId ToeicSessionId { get; private set; }
  public ToeicQuestionPart4Id ToeicQuestionPart4Id { get; private set; }
  public ToeicPart4AnswerId? SelectedAnswerId { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicQuestionPart4? Question { get; private set; }
  public ToeicPart4Answer? SelectedAnswer { get; private set; }

  private Part4QuizSessionAnswer() { }

  public Part4QuizSessionAnswer(ToeicSessionId sessionId, ToeicQuestionPart4Id questionId, ToeicPart4AnswerId? selectedAnswerId, bool isCorrect)
  {
    ToeicSessionId = sessionId;
    ToeicQuestionPart4Id = questionId;
    SelectedAnswerId = selectedAnswerId;
    IsCorrect = isCorrect;
  }
}
