using System;
public class StrengthPotion : Item, IConsumable
{
    public string Name { get; } = "Зелье силы";
    public string Description { get; } = "Увеличивает урон на 20% на 3 хода";
    public int DamageBonusPercent { get; } = 20;
    public int Duration { get; } = 3;

    public StrengthPotion()
    {
        Id = Guid.NewGuid();
        Weight = 0.3;
        InitialPrice = 50.0;
    }

    public void Use(Player player)
    {
        player.AddDamageBonus(DamageBonusPercent, Duration);
    }

    public override string ToString()
    {
        return $"{Name} (+{DamageBonusPercent}% урона на {Duration} хода, Вес: {Weight}кг)";
    }
}