namespace Lesson12;

public interface IItem
{
    string Name { get; }
    bool isStackable { get; }
}

public interface IUsable
{
    void Use();
}

public interface IEquippable
{
    void Equip();
}

public interface IDroppable
{
    void Drop();
}
// IItem
// Weapon: Item
// Block: Item
// Inventory    List<ITtem>
// InventoryPrinter
// InventoryFilter