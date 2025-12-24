namespace FormulatrixRepositoryManager;

public interface IItemType
{

    int TypeId { get; }
    void Validate(string content);
}