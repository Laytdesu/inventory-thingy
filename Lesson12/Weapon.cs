namespace Lesson12;

public class Weapon : IItem, IUsable, IDroppable
{
    public string Name { get; }
    public bool isStackable { get; }
    public byte Durability { get; private set; }
    public double Damage { get; }

    public Weapon(string name, byte durability, double damage)
    {
        Name = name;
        isStackable = false;
        Durability = durability;
        Damage = damage;
    }

    public void Use()
    {
        Console.WriteLine("You hit an innocent villager, you jerk");
        Durability--;
    }

    public void Drop()
    {
        Console.WriteLine("You threw your amazing sword out");
    }
}