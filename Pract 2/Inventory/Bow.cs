using System;

public class Bow : Item, IWeapon
{
    public string Name { get; set; } = "Охотничий лук";
    public int DamageBonus { get; set; } = 10;
    public double Range { get; set; } = 25.0; // Дальняя дистанция
    public WeaponType Type { get; } = WeaponType.Ranged;
    private static readonly Random _random = new Random();

    public Bow()
    {
        Id = Guid.NewGuid();
        Weight = 2.0;
        InitialPrice = 80.0;
    }

    public double DoDamage(double x, double y)
    {
        double distance = Math.Sqrt(x * x + y * y);
        
        if (!CanAttackAtDistance(distance))
            return 0;
        
        // Дальний урон зависит от дистанции
        double baseDamage = _random.Next(15, 25) + DamageBonus;
        
        // Оптимальная дистанция для лука - средняя
        if (distance < 5)
        {
            // Слишком близко - штраф
            baseDamage *= 0.7;
        }
        else if (distance > 15)
        {
            // Слишком далеко - штраф
            double distancePenalty = (distance - 15) * 0.05;
            baseDamage *= Math.Max(0.5, 1 - distancePenalty);
        }
        
        return Math.Round(baseDamage, 1);
    }

    public bool CanAttackAtDistance(double distance)
    {
        // У лука есть минимальная дистанция
        return distance >= 2 && distance <= Range;
    }

    public override string ToString()
    {
        return $"{Name} (+{DamageBonus} урона, Дистанция: 2-{Range}, Вес: {Weight}кг)";
    }
}