namespace EnglishService.Core.ToeicAggregate;

public class Part6QuizSessionAnswer
{
  public int Id { get; private set; }
  public ToeicSessionId ToeicSessionId { get; private set; }
  public ToeicQuestionPart6Id ToeicQuestionPart6Id { get; private set; }
  public ToeicPart6AnswerId? SelectedAnswerId { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicQuestionPart6? Question { get; private set; }
  public ToeicPart6Answer? SelectedAnswer { get; private set; }

  public Part6QuizSessionAnswer(ToeicSessionId toeicSessionId, ToeicQuestionPart6Id toeicQuestionPart6Id, ToeicPart6AnswerId? selectedAnswerId, bool isCorrect)
  {
    ToeicSessionId = toeicSessionId;
    ToeicQuestionPart6Id = toeicQuestionPart6Id;
    SelectedAnswerId = selectedAnswerId;
    IsCorrect = isCorrect;
  }
}
