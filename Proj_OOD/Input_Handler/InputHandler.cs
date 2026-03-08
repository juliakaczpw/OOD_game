namespace Proj_OOD.Input_Handler;

using Proj_OOD.Model;


public abstract class InputHandler
{
    private InputHandler? _next;

    public InputHandler SetNext(InputHandler next)
    {
        _next = next;
        return next; //zwracam next zeby mozna bylo chainowac
    }

    public virtual void Handle(ConsoleKey key, Player player, Room room)
    {
        _next?.Handle(key, player, room);
        //?. - null safe call
    }
}