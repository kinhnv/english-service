using EnglishService.Core.EnglishAggregate;

namespace EnglishService.Core.DictionaryWordAggregate;

public class DictionaryWordTag
{
  public DictionaryWordId DictionaryWordId { get; private set; }
  public TagId TagId { get; private set; }
  public Tag Tag { get; private set; } = null!;

  private DictionaryWordTag() { }

  public DictionaryWordTag(DictionaryWordId wordId, TagId tagId)
  {
    DictionaryWordId = wordId;
    TagId = tagId;
  }
}
