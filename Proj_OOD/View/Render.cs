namespace Proj_OOD.View;

using Proj_OOD.Model;

public class Render
{
    public void Draw(Room room, Player player)
    {
        Console.SetCursorPosition(0, 0);
    
        for (int r = 0; r < Room.Rows; r++)
        {
            for (int c = 0; c < Room.Cols; c++)
            {
                if (r == player.Row && c == player.Col)
                {
                    Console.Write(player.Symbol());
                }else if (room.HasItems(r, c))
                {
                    Console.Write(room.GetItems(r, c)[0].Symbol);
                }
                else
                {
                    Console.Write(room.GetCell(r, c).Symbol());
                    //Console.Write(' ');
                }
        
            }
            Console.WriteLine();
        }
    }
}