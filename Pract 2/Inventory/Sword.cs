using System;

public class Sword : Item, IWeapon
{
    public string Name { get; set; } = "Меч воина";
    public int DamageBonus { get; set; } = 15;
    public double Range { get; set; } = 2.0; // Очень короткая дистанция
    public WeaponType Type { get; } = WeaponType.Melee;
    private static readonly Random _random = new Random();

    public Sword()
    {
        Id = Guid.NewGuid();
        Weight = 3.5;
        InitialPrice = 100.0;
    }

    public double DoDamage(double x, double y)
    {
        double distance = Math.Sqrt(x * x + y * y);
        
        if (!CanAttackAtDistance(distance))
            return 0;
        
        // Ближний бой - высокий урон
        return _random.Next(25, 40) + DamageBonus;
    }

    public bool CanAttackAtDistance(double distance)
    {
        return distance <= Range;
    }

    public override string ToString()
    {
        return $"{Name} (+{DamageBonus} урона, Дистанция: {Range}, Вес: {Weight}кг)";
    }
}