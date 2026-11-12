namespace EnglishService.Core.EnglishAggregate;

public class Tag : EntityBase<Tag, TagId>, IAggregateRoot
{
  public string Name { get; private set; }
  public DateTime CreatedAt { get; private set; }

  public Tag(string name)
  {
    Name = name;
    CreatedAt = DateTime.UtcNow.AddHours(7);
  }

  public Tag UpdateName(string newName)
  {
    Name = newName;
    return this;
  }
}
