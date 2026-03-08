namespace Proj_OOD.Input_Handler.WASD;
using Proj_OOD.Model;

public class MoveUp : InputHandler
{
    public override void Handle(ConsoleKey key, Player player, Room room)
    {
        if (key == ConsoleKey.W)
            player.Move(Directions.Up, room);
        else
            base.Handle(key, player, room); //przekazuje dalej
    }
}