namespace Proj_OOD.Input_Handler.WASD;
using Proj_OOD.Model;

public class MoveDown : InputHandler
{
    public override void Handle(ConsoleKey key, Player player, Room room)
    {
        if (key == ConsoleKey.S)
            player.Move(Directions.Down, room);
        else
            base.Handle(key, player, room);
    }
    
}