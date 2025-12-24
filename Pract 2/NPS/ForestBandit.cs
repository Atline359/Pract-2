using System;

public class ForestBandit : Bandit
{
    // Конструктор вызывает конструктор базового класса
    public ForestBandit(string name) : base(name)
    {
        Level = 5;
        HealthPoints = 200.0;
        ExpGranted = 60.0;
    }

    public override double GetExp()
    {
        if (HealthPoints > 0)
            throw new MethodAccessException("Нельзя получить опыт за живого Npc!");

        ExpGranted *= 2.0;
        return base.GetExp();
    }

    protected override double GetDamageWithLevelBonus()
    {
        return base.GetDamageWithLevelBonus() * 1.08;
    }
    
    public override object Loot()
    {
        base.Loot();
        
        var random = new Random();
        int gold = random.Next(10, 25) * Level;
        
        if (random.Next(0, 4) == 0) // 25% шанс (было 33%)
        {
            return $"Лук охотника и {gold} золота";
        }
        
        return $"{gold} золота";
    }
    
    public override string ToString()
    {
        return $"Лесной бандит '{Name}' (Уровень: {Level}, Здоровье: {HealthPoints:F1})";
    }
}