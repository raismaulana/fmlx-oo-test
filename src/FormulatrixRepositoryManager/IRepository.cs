namespace FormulatrixRepositoryManager;

public interface IRepository
{
    Item? FindOneByItemName(string itemName);
    void Insert(Item item);
    void Delete(string itemName);
}