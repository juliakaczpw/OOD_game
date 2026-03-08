namespace Proj_OOD.Model;
using Proj_OOD.Items;
using System.Collections.Generic;

public class Room
{
    public const int Rows = 20;
    public const int Cols = 40;

    private Cell[,] _grid; //we make it an arr cause rows and cols
    
    
    public Room()
    {
        _grid = new Cell[Rows, Cols];
        BuildGrid();
        PlacePredefinedItems();
    }
    private void BuildGrid()
    {
        for (int r = 0; r < Rows; r++)
        { for (int c = 0; c < Cols; c++)
            {
                _grid[r, c] = new FloorCell();
            }
        }
        
        for (int r = 0; r < Rows; r++)
        {
            _grid[r, 0] = new WallCell();
            _grid[r, Cols - 1] = new WallCell();
        }
        
        for (int c = 0; c < Cols; c++)
        {
            _grid[0, c] = new WallCell();
            _grid[Rows - 1, c] = new WallCell();
        }
    }
    
    
    public void PlaceItem(Item item, int row, int col)
    {
        _grid[row, col].AddItem(item);
    }

    public IReadOnlyList<Item> GetItems(int row, int col)
    {
        return _grid[row, col].Items;
    }

    public void RemoveItem(Item item, int row, int col)
    {
        _grid[row, col].RemoveItem(item);
    }

    public bool HasItems(int row, int col)
    {
        return _grid[row, col].HasItem;
    }
    public Cell GetCell(int row, int col) => _grid[row, col];
    
    public bool IsInside(int row, int col)
    {
        return row >= 0 && row < Rows && col >= 0 && col < Cols;
    }
    
    
    private void PlacePredefinedItems()
    {
        PlaceItem(new Sword(),5,5);
        PlaceItem(new Axe(),5, 11);
        PlaceItem(new Katana(),8,5);

        PlaceItem(new EmptyBottle(),10,10);
        PlaceItem(new Book(),10, 13);
        PlaceItem(new Rock(),10, 16);

        PlaceItem(new Coin(),3, 3);
        PlaceItem(new Coin(),3, 4);
        PlaceItem(new Coin(),3,  5);
        PlaceItem(new GoldBar(), 15, 20);
    }

}