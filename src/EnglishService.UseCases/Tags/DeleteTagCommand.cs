using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.DictionaryWordAggregate.Specifications;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Tags;

public record DeleteTagCommand(int Id, bool Force = false) : ICommand<Result>;

public class DeleteTagHandler(
  IRepository<Tag> _repository,
  IReadRepository<DictionaryWord> _wordRepository,
  IReadRepository<ToeicQuestionPart1> _part1Repository,
  IReadRepository<ToeicQuestionPart2> _part2Repository,
  IReadRepository<ToeicConversationPart3> _part3Repository,
  IReadRepository<ToeicTalkPart4> _part4Repository,
  IReadRepository<ToeicQuestionPart5> _part5Repository,
  IReadRepository<ToeicPassagePart6> _part6Repository,
  IReadRepository<ToeicPassageSetPart7> _part7Repository,
  IReadRepository<ToeicSession> _sessionRepository)
  : ICommandHandler<DeleteTagCommand, Result>
{
    public async ValueTask<Result> Handle(DeleteTagCommand command, CancellationToken ct)
    {
        var tagId = TagId.From(command.Id);

        if (!command.Force)
        {
            var usedIn = new List<string>();
            if (await _wordRepository.AnyAsync(new DictionaryWordsByTagIdSpec(tagId), ct))
                usedIn.Add("dictionary words");
            if (await _part1Repository.AnyAsync(new ToeicQuestionPart1sByTagIdSpec(tagId), ct))
                usedIn.Add("Part 1 questions");
            if (await _part2Repository.AnyAsync(new ToeicQuestionPart2sByTagIdSpec(tagId), ct))
                usedIn.Add("Part 2 questions");
            if (await _part3Repository.AnyAsync(new ToeicConversationPart3sByTagIdSpec(tagId), ct))
                usedIn.Add("Part 3 conversations");
            if (await _part4Repository.AnyAsync(new ToeicTalkPart4sByTagIdSpec(tagId), ct))
                usedIn.Add("Part 4 talks");
            if (await _part5Repository.AnyAsync(new ToeicQuestionPart5sByTagIdSpec(tagId), ct))
                usedIn.Add("Part 5 questions");
            if (await _part6Repository.AnyAsync(new ToeicPassagePart6sByTagIdSpec(tagId), ct))
                usedIn.Add("Part 6 passages");
            if (await _part7Repository.AnyAsync(new ToeicPassageSetPart7sByTagIdSpec(tagId), ct))
                usedIn.Add("Part 7 passage sets");
            if (await _sessionRepository.AnyAsync(new ToeicSessionsByTagIdSpec(tagId), ct))
                usedIn.Add("quiz sessions");

            if (usedIn.Count > 0)
                return Result.Conflict($"Tag is in use by: {string.Join(", ", usedIn)}");
        }

        var tag = await _repository.GetByIdAsync(tagId, ct);
        if (tag is null)
            return Result.NotFound();

        await _repository.DeleteAsync(tag, ct);
        return Result.Success();
    }
}
