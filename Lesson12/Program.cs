using Lesson12;

Inventory inv = new Inventory();
InventoryPrinter invPrinter = new InventoryPrinter();

inv.Add(new Weapon("Emerald Sword", 100, 15.5));
inv.Add(new Block("Magma Block"));
inv.Add(new Block("Magma Block"));

for (int i = 0; i < 256; i++)
{
    inv.Add(new Block("Diamond Block"));

}

invPrinter.Print(inv);


    inv.RemoveItem(new Block("Diamond Block"));


Console.WriteLine("----------------------------------------------------");
invPrinter.Print(inv);
