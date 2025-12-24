namespace FormulatrixRepositoryManager.Tests;

public class FormulatrixRepositoryTests
{
    [Fact]
    public void Cannot_use_before_initialize()
    {
        var repo = new RepositoryManager();

        Assert.Throws<InvalidOperationException>(() =>
            repo.Register("a", "{}", 1));
    }

    [Fact]
    public void Initialize_only_once()
    {
        var repo = new RepositoryManager();
        repo.Initialize();

        Assert.Throws<InvalidOperationException>(() => repo.Initialize());
    }


    [Fact]
    public void Initialize_is_thread_safe()
    {
        var repo = new RepositoryManager();

        Parallel.For(0, 10, _ =>
        {
            try { repo.Initialize(); }
            catch { }
        });

        repo.Register("item", "{}", 1);

        Assert.Equal("{}", repo.Retrieve("item"));
    }

    [Fact]
    public void Register_and_retrieve()
    {
        var repo = new RepositoryManager();
        repo.Initialize();

        repo.Register("item1", "{}", 1);
        repo.Register("item2", "<xml/>", 2);

        var value = repo.Retrieve("item1");
        var value2 = repo.Retrieve("item2");

        Assert.Equal("{}", value);
        Assert.Equal("<xml/>", value2);
    }

    [Fact]
    public void Cannot_overwrite()
    {
        var repo = new RepositoryManager();
        repo.Initialize();

        repo.Register("item1", "{}", 1);

        Assert.Throws<InvalidOperationException>(() =>
            repo.Register("item1", "<xml/>", 2));
    }

    [Fact]
    public void GetType_returns_correct_type()
    {
        var repo = new RepositoryManager();
        repo.Initialize();

        repo.Register("item1", "<xml/>", 2);

        Assert.Equal(2, repo.GetType("item1"));
    }

    [Fact]
    public void Deregister_removes_item()
    {
        var repo = new RepositoryManager();
        repo.Initialize();

        repo.Register("item1", "{}", 1);
        repo.Deregister("item1");

        Assert.Throws<KeyNotFoundException>(() =>
            repo.Retrieve("item1"));
    }
}
