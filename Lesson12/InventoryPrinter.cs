namespace Lesson12;

public class InventoryPrinter
{
    public void Print(Inventory inventoryIn)
    {
        Console.WriteLine($"Inventory contains:");
        foreach (var item in inventoryIn._invList)
        {
            if (item.Key.isStackable)
            {
                int stackCount = item.Value / 64;
                int stackLeftover = item.Value % 64; 
                if(stackCount > 0 && stackLeftover > 0)
                {
                    Console.WriteLine($"{item.Key.Name}:\n\tItem Count: {stackCount} Stacks and {stackLeftover} Items");
                }
                else if (stackCount > 0)
                {
                    Console.WriteLine($"{item.Key.Name}:\n\tItem Count: {stackCount} Stacks");

                }
                else
                {
                    Console.WriteLine($"{item.Key.Name}:\n\tItem Count: {stackLeftover} Items");

                }
            }
            else
            {
                Console.WriteLine($"{item.Key.Name}:\n\tItem Count: 1");
            }
        }
    }
}