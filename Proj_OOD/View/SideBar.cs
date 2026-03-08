namespace Proj_OOD.View;

using Proj_OOD.Model;
using Proj_OOD.Items;
using System.Collections.Generic;

public class SideBar
{
    private const int StartCol = Room.Cols + 3;

    public void Draw(Room room, Player player)
    {
        List<string> lines = BuildSidebar(room, player);

        for (int r = 0; r < Room.Rows; r++)
        {
            Console.SetCursorPosition(StartCol, r);
            string line = r < lines.Count ? lines[r] : "";
            Console.Write(line.PadRight(40));
        }
    }
    
    private List<string> BuildSidebar(Room room, Player player)
    {
        var line = new List<string>();

        line.Add("> Equipped <");
        line.Add($"  L: ");
        line.Add($"  R: ");

        line.Add("");
        line.Add("> On ground <");
        var itemsHere = room.GetItems(player.Row, player.Col);
        if (itemsHere.Count == 0)
        {
            line.Add("  (nothing)");
        }
        else
        {
            foreach (var item in itemsHere)
                line.Add($"  {item.Name}: {item.Description}");
        }

        line.Add("");
        line.Add("> Inventory <");
        if (player.Inventory.Count == 0)
        {
            line.Add("  (empty)");
        }
        else
        {
            for (int i = 0; i < player.Inventory.Count; i++)
                line.Add($"  {i + 1}. [{player.Inventory[i].Symbol}] {player.Inventory[i].Name}");
        }

        line.Add("");
        line.Add("> Stats <");
        line.Add($"  HP:  {player.Health}   STRENGTH: {player.Strength}");
        line.Add($"  DEXTERITY: {player.Dexterity}   LUCK: {player.Luck}");
        line.Add($"  AGGRESSION: {player.Aggression}   WISDOM: {player.Wisdom}");
        line.Add($"  Coins: {player.Coins}   Gold: {player.Gold}");

        line.Add("");
        line.Add("> Controling  <");
        line.Add("  WASD - move   E - pick up   Q - quit");

        return line;
    }

}