namespace Proj_OOD.Input_Handler.WASD;
using Proj_OOD.Model;

public class MoveLeft : InputHandler
{
    public override void Handle(ConsoleKey key, Player player, Room room)
    {
        if (key == ConsoleKey.A)
            player.Move(Directions.Left, room);
        else
            base.Handle(key, player, room);
    }
    
}