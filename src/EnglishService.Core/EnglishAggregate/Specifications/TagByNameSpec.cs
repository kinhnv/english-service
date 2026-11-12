namespace EnglishService.Core.EnglishAggregate.Specifications;

public class TagByNameSpec : SingleResultSpecification<Tag>
{
    public TagByNameSpec(string name)
    {
        Query.Where(t => t.Name == name);
    }
}
