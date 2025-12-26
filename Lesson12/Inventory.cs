namespace Lesson12;

public class Inventory
{
    public Dictionary<IItem, int> _invList = new();

    public void Add(IItem itemIn)
    {
        if(_invList.ContainsKey(itemIn))
        {
            _invList[itemIn] = _invList[itemIn] + 1;
        }
        else
        {
            _invList[itemIn] = 1;
        }
    }

    public void RemoveItem(IItem itemIn)
    {
        if (_invList.ContainsKey(itemIn))
        {
            _invList.Remove(itemIn);
        }
    }

    public void DropOne(IItem itemIn)
    {
        if(_invList.ContainsKey(itemIn) && _invList[itemIn] > 1)
        {
            _invList[itemIn] = _invList[itemIn] - 1;
        }
        else if (_invList.ContainsKey(itemIn))
        {
            RemoveItem(itemIn);
        }
    }

    // public IReadOnlyList<IItem> GetAll() => _invList;
}