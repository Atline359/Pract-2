using System;
public class HealthPotion : Item, IConsumable
{
    public string Name { get; } = "Зелье здоровья";
    public string Description { get; } = "Восстанавливает 50 здоровья";
    public int HealAmount { get; } = 50;

    public HealthPotion()
    {
        Id = Guid.NewGuid();
        Weight = 0.5;
        InitialPrice = 30.0;
    }

    public void Use(Player player)
    {
        player.ReceiveHealing(HealAmount);
    }

    public override string ToString()
    {
        return $"{Name} (+{HealAmount} HP, Вес: {Weight}кг)";
    }
}