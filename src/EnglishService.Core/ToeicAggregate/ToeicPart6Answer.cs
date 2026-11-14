namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart6Answer : EntityBase<ToeicPart6Answer, ToeicPart6AnswerId>
{
    public ToeicQuestionPart6Id ToeicQuestionPart6Id { get; private set; }
    public string Text { get; private set; }
    public bool IsCorrect { get; private set; }

    public ToeicPart6Answer(ToeicQuestionPart6Id toeicQuestionPart6Id, string text, bool isCorrect)
    {
        ToeicQuestionPart6Id = toeicQuestionPart6Id;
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
