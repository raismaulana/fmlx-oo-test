namespace FormulatrixRepositoryManager;

public class RepositoryManager
{
    private const int NotInitialized = 0;
    private const int Initializing    = 1;
    private const int Initialized     = 2;
    private int _state = NotInitialized;
    
    private readonly Lock _sync = new();
    private IRepository _repository = default!;
    private readonly Dictionary<int, IItemType> _supportedItemType = [];

    public void Register(string itemName, string itemContent, int itemType)
    {
        Execute(() =>
        {
            ValidateItemType(itemContent, itemType);

            var item = _repository.FindOneByItemName(itemName);
            if (item != null) throw new InvalidOperationException($"Item '{itemName}' already exists.");

            item = new Item(itemName, itemContent, itemType);

            _repository.Insert(item);
        });
    }

    public string Retrieve(string itemName)
    {
        return Execute(() =>
        {
            return _repository.FindOneByItemName(itemName)?.Content
                ?? throw new KeyNotFoundException($"Item '{itemName}' not found.");
        });
    }

    public int GetType(string itemName)
    {
        return Execute(() =>
        {
            return _repository.FindOneByItemName(itemName)?.Type 
                ?? throw new KeyNotFoundException($"Item '{itemName}' not found.");
        });
    }

    public void Deregister(string itemName)
    {
        Execute(() =>
        {
            _repository.Delete(itemName);
        });
    }

    public void Initialize()
    {
        Initialize(new InMemoryRepository());
    }

    private void Initialize(IRepository repository)
    {
        if (Interlocked.CompareExchange(ref _state, Initializing, NotInitialized) != NotInitialized)
            throw new InvalidOperationException("Already initialized.");

        try
        {
            RegisterItemType(new JsonItemType());
            RegisterItemType(new XmlItemType());

            RegisterRepository(repository);

            Volatile.Write(ref _state, Initialized);
        }
        catch
        {
            Volatile.Write(ref _state, NotInitialized);
            throw;
        }
    }

    private void EnsureInitialized(string errorMessage)
    {
        if (Volatile.Read(ref _state) != Initialized)
            throw new InvalidOperationException(errorMessage);
    }

    private void EnsureInitializing(string errorMessage)
    {
        if (Volatile.Read(ref _state) != Initializing)
            throw new InvalidOperationException(errorMessage);
    }

    private T Execute<T>(Func<T> action)
    {
        EnsureInitialized("RepositoryManager not initialized.");

        lock (_sync)
        {
            return action();
        }
    }

    private void Execute(Action action)
    {
        EnsureInitialized("RepositoryManager not initialized.");

        lock (_sync)
        {
            action();
        }
    }

    private void RegisterItemType(IItemType itemType)
    {
        EnsureInitializing("ItemType can only be registered during initialization.");

        if (!_supportedItemType.TryAdd(itemType.TypeId, itemType))
            throw new InvalidOperationException($"Duplicate Item TypeId: '{itemType.TypeId}'.");
    }

    private void RegisterRepository(IRepository repository)
    {
        EnsureInitializing("Repository can only be registered during initialization.");

        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    private void ValidateItemType(string content, int itemTypeId)
    {
        if (!_supportedItemType.TryGetValue(itemTypeId, out var itemType))
            throw new ArgumentException("Unsupported item type");

        itemType.Validate(content);
    }

}
