namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart4Answer : EntityBase<ToeicPart4Answer, ToeicPart4AnswerId>
{
    public ToeicQuestionPart4Id ToeicQuestionPart4Id { get; private set; }
    public string Text { get; private set; } = null!;
    public bool IsCorrect { get; private set; }

    public ToeicQuestionPart4? Question { get; private set; }

    private ToeicPart4Answer() { }

    public ToeicPart4Answer(ToeicQuestionPart4Id questionId, string text, bool isCorrect)
    {
        ToeicQuestionPart4Id = questionId;
        Text = text;
        IsCorrect = isCorrect;
    }

    /// <summary>In-place edit: keeps the id that quiz history and scores point to.</summary>
    public void Update(string text, bool isCorrect)
    {
        Text = text;
        IsCorrect = isCorrect;
    }
}
