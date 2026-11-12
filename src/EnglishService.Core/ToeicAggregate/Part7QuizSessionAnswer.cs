namespace EnglishService.Core.ToeicAggregate;

public class Part7QuizSessionAnswer
{
  public int Id { get; private set; }
  public ToeicSessionId ToeicSessionId { get; private set; }
  public ToeicQuestionPart7Id ToeicQuestionPart7Id { get; private set; }
  public ToeicPart7AnswerId? SelectedAnswerId { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicQuestionPart7? Question { get; private set; }
  public ToeicPart7Answer? SelectedAnswer { get; private set; }

  public Part7QuizSessionAnswer(ToeicSessionId toeicSessionId, ToeicQuestionPart7Id toeicQuestionPart7Id, ToeicPart7AnswerId? selectedAnswerId, bool isCorrect)
  {
    ToeicSessionId = toeicSessionId;
    ToeicQuestionPart7Id = toeicQuestionPart7Id;
    SelectedAnswerId = selectedAnswerId;
    IsCorrect = isCorrect;
  }
}
