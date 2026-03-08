namespace Proj_OOD.Items;
using Proj_OOD.Model;


public abstract class Trash : Item
{
    
}

public class EmptyBottle : Trash
{
    public override string Name => "Empty Bottle";
    public override string Symbol => "b";
    public override string Description => "Unfortunate ";
}

public class Book : Trash
{
    public override string Name => "Old Book";
    public override string Symbol => "C";
    public override string Description => "Unfortunate";
}

public class Rock : Trash
{
    public override string Name => "Small Rock";
    public override string Symbol => ".";
    public override string Description => "Useless.";
}