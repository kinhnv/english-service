using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.EnglishAggregate.Specifications;

namespace EnglishService.UseCases.Tags;

public record CreateTagCommand(string Name) : ICommand<Result<TagId>>;

public class CreateTagHandler(IRepository<Tag> _repository)
  : ICommandHandler<CreateTagCommand, Result<TagId>>
{
    public async ValueTask<Result<TagId>> Handle(CreateTagCommand command, CancellationToken ct)
    {
        var existing = await _repository.FirstOrDefaultAsync(new TagByNameSpec(command.Name), ct);
        if (existing is not null)
            return Result.Conflict("Tag name already exists");

        var entity = new Tag(command.Name);
        var created = await _repository.AddAsync(entity, ct);
        return created.Id;
    }
}
