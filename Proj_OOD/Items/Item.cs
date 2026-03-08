namespace Proj_OOD.Items;
using Proj_OOD.Model;

public abstract class Item
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public abstract string Symbol { get; }
    
    public virtual bool IsTwoHanded => false;

    public virtual void OnPickedUp(Player player, Room room)
    {
        player.AddToInventory(this);
    }
    
}