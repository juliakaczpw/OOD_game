namespace Proj_OOD.Input_Handler;
using Proj_OOD.Model;

public class QuitHandler :InputHandler
{
    public bool ShouldQuit { get; private set; } = false;  //flaga czy w ogole chce wyjsc

    public override void Handle(ConsoleKey key, Player player, Room room)
    {
        if (key == ConsoleKey.Q)
            ShouldQuit = true;
        else
            base.Handle(key, player, room);
    }
    
}