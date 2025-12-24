namespace FormulatrixRepositoryManager
{
    public class Item(string name, string content, int type)
    {
        public string Name { get; } = name;
        public string Content { get; } = content;
        public int Type { get; } = type;
    }
}