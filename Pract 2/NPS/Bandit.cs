using System;

public class Bandit : Npc, IMele, IRange
{
    private static readonly Random _random = new Random();
    
    // Добавляем конструктор
    public Bandit(string name) : base(name) // Вызываем конструктор базового класса
    {
        Level = 3;
        HealthPoints = 120.0;
        ExpGranted = 40.0;
    }

    protected override double DoSomeDmg()
    {
        return 12.0 * Level - 1;
    }

    public double DoMeleDmg(double x, double y)
    {
        var distance = Math.Sqrt(Math.Pow(x - CurrentCoordinates.x, 2) + 
                                 Math.Pow(y - CurrentCoordinates.y, 2));

        if (distance > 2)
            return 0;

        return GetDamageWithLevelBonus();
    }

    public double DoRangeDmg(double x, double y)
    {
        var distance = Math.Sqrt(Math.Pow(x - CurrentCoordinates.x, 2) + 
                                 Math.Pow(y - CurrentCoordinates.y, 2));

        if (distance <= 2 || distance > 20)
            return 0;

        return GetDamageWithLevelBonus() * 0.8; // Дальняя атака слабее
    }
    
    public override object Loot()
    {
        base.Loot(); // Проверяем, что NPC мёртв
        
        // Бандиты могут дропать золото
        int gold = _random.Next(3, 15) * Level;
        return gold;
    }
    
    public override string ToString()
    {
        return $"Бандит '{Name}' (Уровень: {Level}, Здоровье: {HealthPoints:F1})";
    }
}