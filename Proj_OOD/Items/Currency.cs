namespace Proj_OOD.Items;

using Proj_OOD.Model;
public abstract class Currency : Item
{
    public abstract int Value { get; }
    
}

public class Coin : Currency
{
    public override string Name => "Coin";
    public override string Symbol => "c";
    public override string Description => $"Worth {Value}.";
    public override int    Value => 1;
    
    public override void OnPickedUp(Player player, Room room)
    {
        player.AddCoins(Value);
    }
}


public class GoldBar : Currency
{
    public override string Name => "Gold Bar";
    public override string Symbol => "$";
    public override string Description => $"Worth {Value}!";
    public override int Value => 10;

    public override void OnPickedUp(Player player, Room room)
    {
        player.AddGold(Value);
    }
}