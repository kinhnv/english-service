namespace EnglishService.Core.ToeicAggregate;

/// <summary>
/// A knowledge (lesson in knowledge-service, e.g. a grammar point) a TOEIC question practises. <see cref="KnowledgeId"/> is
/// knowledge-service's id — no replica here (the PWA fetches the lessons itself), so it is not checked. Deleting the
/// question deletes its links.
/// </summary>
public class ToeicQuestionKnowledge
{
  public ToeicQuestionId QuestionId { get; private set; }
  public int KnowledgeId { get; private set; }

  private ToeicQuestionKnowledge() { }

  public ToeicQuestionKnowledge(ToeicQuestionId questionId, int knowledgeId)
  {
    QuestionId = questionId;
    KnowledgeId = knowledgeId;
  }
}
