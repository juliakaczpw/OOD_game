namespace Proj_OOD.Input_Handler;
using Proj_OOD.Model;
using Proj_OOD.Items;

public class PickUpHandler : InputHandler
{
    public override void Handle(ConsoleKey key, Player player, Room room)
    {
        if (key == ConsoleKey.E)
            player.PickUp(room);
        else
            base.Handle(key, player, room);
    }
    
}
