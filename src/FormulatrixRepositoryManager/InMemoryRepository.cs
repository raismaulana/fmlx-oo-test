namespace FormulatrixRepositoryManager;

public class InMemoryRepository : IRepository
{
    private readonly List<Item> _db = [];

    public void Insert(Item item)
    {
        _db.Add(item);
    }

    public Item? FindOneByItemName(string itemName)
    {
        return _db.FirstOrDefault(i => i.Name == itemName);
    }

    public void Delete(string itemName)
    {
        var item = FindOneByItemName(itemName);
        if (item != null)
            _db.Remove(item);
    }
}