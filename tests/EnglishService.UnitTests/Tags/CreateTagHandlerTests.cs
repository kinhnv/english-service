namespace EnglishService.UnitTests.Tags;

public class CreateTagHandlerTests
{
    private readonly IRepository<Tag> _mockRepo = Substitute.For<IRepository<Tag>>();
    private readonly CreateTagHandler _handler;

    public CreateTagHandlerTests()
    {
        _handler = new CreateTagHandler(_mockRepo);
    }

    private static Tag CreateTagWithId(int id, string name = "Test Tag")
    {
        var tag = new Tag(name);
        tag.GetType().BaseType!.GetProperty("Id")!.SetValue(tag, TagId.From(id));
        return tag;
    }

    [Fact]
    public async Task Handle_WithValidName_CreatesTagAndReturnsId()
    {
        // Arrange
        var command = new CreateTagCommand("New Tag");
        var created = CreateTagWithId(42, "New Tag");
        _mockRepo.AddAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>()).Returns(created);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(TagId.From(42));
        await _mockRepo.Received(1).AddAsync(
            Arg.Is<Tag>(t => t.Name == "New Tag"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var command = new CreateTagCommand("Existing Tag");
        var existing = CreateTagWithId(1, "Existing Tag");
        _mockRepo.FirstOrDefaultAsync(Arg.Any<TagByNameSpec>(), Arg.Any<CancellationToken>()).Returns(existing);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        result.Errors.ShouldContain("Tag name already exists");
        await _mockRepo.DidNotReceive().AddAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }
}
