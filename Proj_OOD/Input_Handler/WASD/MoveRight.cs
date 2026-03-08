namespace Proj_OOD.Input_Handler.WASD;
using Proj_OOD.Model;

public class MoveRight : InputHandler
{
    public override void Handle(ConsoleKey key, Player player, Room room)
    {
        if (key == ConsoleKey.D)
            player.Move(Directions.Right, room);
        else
            base.Handle(key, player, room);
    }
}