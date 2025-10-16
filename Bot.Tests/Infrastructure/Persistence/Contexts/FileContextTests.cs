using Bot.Infrastructure.Persistence.Contexts;
using Bot.Infrastructure.Services;

namespace Bot.Infrastructure.Tests.Persistence.Contexts;

[TestFixture]
public class FileContextTests
{
    private FileContext _fileContext;
    private PollyService _pollyService;

    [OneTimeTearDown]
    public void Cleanup()
    {
        if (Directory.Exists(FileContext.DATA_DIR))
        {
            Directory.Delete(FileContext.DATA_DIR, true);
        }
    }

    [Test]
    public async Task GetValueAsync_ShouldCreateNewInstance()
    {
        // Act
        var result = await _fileContext.GetValueAsync<TestObject>();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.InstanceOf<TestObject>());
    }

    [Test]
    public async Task GetValueAsync_ShouldReturnDeserializedObject()
    {
        // Arrange
        var testObject = new TestObject { Id = 1, Name = "GetValueAsync_ShouldReturnDeserializedObject" };
        await _fileContext.SetValueAsync(testObject);

        // Act
        var result = await _fileContext.GetValueAsync<TestObject>();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(testObject.Id));
        Assert.That(result.Name, Is.EqualTo(testObject.Name));
    }

    [SetUp]
    public void Setup()
    {
        _pollyService = new PollyService();
        _fileContext = new FileContext(_pollyService);
    }

    private class TestObject()
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}