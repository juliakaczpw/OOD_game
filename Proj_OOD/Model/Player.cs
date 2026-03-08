namespace Proj_OOD.Model;
using Proj_OOD.Items;
using System.Collections.Generic;

public class Player
{
//game state?
    public int Row { get; private set; }
    public int Col { get; private set; }

    //public string Znaczek => "¶";
    
    //Has various attributes such as Strength, Dexterity, Health, Luck, Aggression, and Wisdom.
    public int Strength { get; private set; }
    public int Dexterity { get; private set; }
    public int Health { get; private set; }
    public int Luck { get; private set; }
    public int Aggression { get; private set; }
    public int Wisdom { get; private set; }
    
    
    //itemki
    public int Coins { get; private set; }
    public int Gold  { get; private set; }
    public Item? LeftHand  { get; private set; }
    public Item? RightHand { get; private set; }
    private readonly List<Item> _inventory = new();
    public IReadOnlyList<Item> Inventory => _inventory;

//spojnie z cell.symbol bo nie wiem co z tym zrobic
    public string Symbol() => "¶";

    public Player(int startRow, int startCol)
    {
        Row = startRow;
        Col = startCol;
        
        Strength = 1;
        Dexterity = 1;
        Health = 100;
        Luck = 0;
        Aggression = 0;
        Wisdom = 0;
    }

    //do game logic powinno byc?
    public bool Move(Directions direction, Room room)
    {
        int newRow = Row + direction.DirRow;
        int newCol = Col + direction.DirCol;

        if (!room.IsInside(newRow, newCol)){return false;}
        if (!room.GetCell(newRow, newCol).IsWalkable()){return false;}

        Row = newRow;
        Col = newCol;
        return true;
    }
    
    //handlowanie itemkow
    public bool PickUp(Room room)
    {
        var items = room.GetItems(Row, Col);
        if (items.Count == 0) return false;

        Item item = items[0];
        room.RemoveItem(item, Row, Col);
        item.OnPickedUp(this, room);
        return true;
    }
    
    public void AddToInventory(Item item)
    {
        _inventory.Add(item);
    }
    
    public void AddCoins(int amount) => Coins += amount;
    public void AddGold(int amount)  => Gold  += amount;
    
    
}
