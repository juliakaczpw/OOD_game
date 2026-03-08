using Proj_OOD;
using Proj_OOD.Model;
using Proj_OOD.View;
using Proj_OOD.Input_Handler;
using Proj_OOD.Input_Handler.WASD;


Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.CursorVisible = false; //not flickering yay!!
Console.Clear();

var room = new Room();
var player = new Player(1,1);
var render = new Render();
var quit = new QuitHandler();
var sidebar = new SideBar();
var inputChain = new MoveDown();
inputChain
    .SetNext(new MoveUp())
    .SetNext(new MoveLeft())
    .SetNext(new MoveRight())
    .SetNext(new PickUpHandler())
    .SetNext(quit);




while (!quit.ShouldQuit)
{
    render.Draw(room, player);
    sidebar.Draw(room, player);

    ConsoleKey key = Console.ReadKey(true).Key;

    inputChain.Handle(key, player, room); //passujemy do chaina
}



