using EnglishService.Core.EnglishAggregate;

namespace EnglishService.UseCases.Tags;

public record UpdateTagCommand(int Id, string Name) : ICommand<Result>;

public class UpdateTagHandler(IRepository<Tag> _repository)
  : ICommandHandler<UpdateTagCommand, Result>
{
    public async ValueTask<Result> Handle(UpdateTagCommand command, CancellationToken ct)
    {
        var tag = await _repository.GetByIdAsync(TagId.From(command.Id), ct);
        if (tag is null)
            return Result.NotFound();

        tag.UpdateName(command.Name);
        await _repository.UpdateAsync(tag, ct);
        return Result.Success();
    }
}
