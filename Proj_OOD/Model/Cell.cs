namespace Proj_OOD.Model;

using Proj_OOD.Items;
using System.Collections.Generic;

public abstract class Cell
{
    public abstract string Symbol();
    public abstract bool IsWalkable();
    private readonly List<Item> _items = new();
    public IReadOnlyList<Item> Items => _items;
    public bool HasItem => _items.Count > 0;
    public void AddItem(Item item) => _items.Add(item);
    public void RemoveItem(Item item) => _items.Remove(item);

}

public class FloorCell : Cell
{
    public override string Symbol() => " ";
    public override bool IsWalkable() => true;
}

public class WallCell : Cell
{
    public override string Symbol() => "█";
    public override bool IsWalkable() => false;
}