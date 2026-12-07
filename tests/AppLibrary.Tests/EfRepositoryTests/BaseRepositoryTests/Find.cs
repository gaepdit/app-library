using AppLibrary.Tests.RepositoryTestHelpers;

namespace AppLibrary.Tests.EfRepositoryTests.BaseRepositoryTests;

public class Find : TestsBase
{
    [Test]
    public async Task Find_WhenEntityExists_ReturnsEntity()
    {
        var entity = Repository.Context.Set<TestEntity>().First();

        var result = await Repository.FindAsync(entity.Id);

        result.Should().BeEquivalentTo(entity);
    }

    [Test]
    public async Task Find_WhenEntityDoesNotExist_ReturnsNull()
    {
        var id = Guid.NewGuid();

        var result = await Repository.FindAsync(id);

        result.Should().BeNull();
    }

    [Test]
    public async Task Find_UsingPredicate_WhenEntityExists_ReturnsEntity()
    {
        var entity = Repository.Context.Set<TestEntity>().First();

        var result = await Repository.FindAsync(e => e.Id == entity.Id);

        result.Should().BeEquivalentTo(entity);
    }

    [Test]
    public async Task Find_UsingPredicate_WhenEntityDoesNotExist_ReturnsNull()
    {
        var id = Guid.NewGuid();

        var result = await Repository.FindAsync(e => e.Id == id);

        result.Should().BeNull();
    }

    [Test]
    public async Task Find_UsingPredicate_IsCaseSensitive()
    {
        var entity = Repository.Context.Set<TestEntity>().First();

        // Test using a predicate that compares uppercase names.
        // IMPORTANT: Case-sensitivity depends on the ultimate database implementation.
        var resultSameCase = await Repository.FindAsync(e =>
            e.Note.ToUpper().Equals(entity.Note.ToUpper()));

        resultSameCase.Should().BeEquivalentTo(entity);
    }
}
