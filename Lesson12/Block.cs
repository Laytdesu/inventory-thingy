namespace Lesson12;

public class Block : IItem, IUsable, IDroppable
{
    public string Name { get; }
    public bool isStackable { get; }

    public Block(string name)
    {
        Name = name;
        isStackable = true;
    }

    public void Drop()
    {
        Console.WriteLine("You threw away a single unit of an item");
    }

    public void Use()
    {
        Console.WriteLine("You placed a block");
    }
}