using System;

public class Staff : Item, IMagicWeapon
{
    public string Name { get; set; } = "Магический посох";
    public int DamageBonus { get; set; } = 12;
    public double Range { get; set; } = 15.0;
    public WeaponType Type { get; } = WeaponType.Magic;
    public int ManaCost { get; set; } = 10;
    private static readonly Random _random = new Random();

    public Staff()
    {
        Id = Guid.NewGuid();
        Weight = 2.5;
        InitialPrice = 120.0;
    }

    public double DoDamage(double x, double y)
    {
        double distance = Math.Sqrt(x * x + y * y);
        
        if (!CanAttackAtDistance(distance))
            return 0;
        
        double baseDamage = _random.Next(18, 28) + DamageBonus;
        
        if (distance > 8)
        {
            double distancePenalty = (distance - 8) * 0.1;
            baseDamage *= Math.Max(0.5, 1 - distancePenalty);
        }
        
        return Math.Round(baseDamage, 1);
    }

    public bool CanAttackAtDistance(double distance)
    {
        return distance <= Range;
    }

    public bool HasEnoughMana(int currentMana)
    {
        return currentMana >= ManaCost;
    }

    public void CastSpell(Player player, Npc target)
    {
        // Специальное магическое умение
        Console.WriteLine($"{player.Nickname} произносит заклинание с помощью {Name}!");
        
        // Можно добавить спецэффекты: оглушение, замедление и т.д.
        double damage = DoDamage(0, 0) * 1.5; // Усиленное заклинание
        
        if (!target.TakeDamage(damage))
        {
            // Если враг убит магией, особый эффект
            Console.WriteLine($"Враг испепелён магией! Урон: {damage:F1}");
        }
        else
        {
            Console.WriteLine($"Магический урон: {damage:F1}");
        }
    }

    public override string ToString()
    {
        return $"{Name} (+{DamageBonus} магич. урона, Дистанция: {Range}, Мана: {ManaCost}, Вес: {Weight}кг)";
    }
}