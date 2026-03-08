namespace Proj_OOD.Items;

public abstract class Weapon : Item
{
    public abstract int Damage { get; }
    
}

public class Sword : Weapon
{
    public override string Name => "Sword";
    public override string Symbol => "S";
    public override string Description => $"Heavy sword. Damage: {Damage}";
    public override int Damage => 15;
}

public class Axe : Weapon
{
    public override string Name => "Axe";
    public override string Symbol => "A";
    public override string Description => $"Damage: {Damage}";
    public override int Damage => 20;
}

public class Katana : Weapon
{
    public override string Name => "Katana";
    public override string Symbol => "K";
    public override string Description => $"Damage: {Damage}";
    public override int Damage => 35;
    public override bool IsTwoHanded => true;
}
