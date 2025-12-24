using System;

public class Bull : Npc, IMele
{
    private static readonly Random _random = new Random();
    
    public Bull(string name) : base(name) // Вызываем конструктор базового класса
    {
        Level = 2; // Бык сильнее обычных NPC
        HealthPoints = 150.0; // У быка больше здоровья
        ExpGranted = 50.0; // Даёт больше опыта
    }

    // Реализация абстрактного метода DoSomeDmg из Npc
    protected override double DoSomeDmg()
    {
        // Бык наносит средний урон
        return 25.0 * Level; // 50 урона на уровне 2
    }

    // Реализация метода из интерфейса IMele
    public double DoMeleDmg(double x, double y)
    {
        double distance = Math.Sqrt(Math.Pow(x - CurrentCoordinates.x, 2) + 
                                   Math.Pow(y - CurrentCoordinates.y, 2));

        if (distance > 2) // Бык атакует только вблизи
            return 0;

        return GetDamageWithLevelBonus();
    }

    // Переопределяем метод для получения урона (бык более живучий)
    public override bool TakeDamage(double damage)
    {
        // Бык получает на 20% меньше урона
        double reducedDamage = damage * 0.8;
        
        if (HealthPoints - reducedDamage <= 0)
        {
            HealthPoints = 0;
            return false;
        }
        HealthPoints -= reducedDamage;
        return true;
    }

    // Переопределяем метод для получения добычи
    public override object Loot()
    {
        base.Loot(); // Проверяем, что NPC мёртв
        
        // Бык даёт много мяса
        var meatArray = new Meat[_random.Next(3, 6)]; // 3-5 кусков мяса
        for (int i = 0; i < meatArray.Length; i++)
        {
            meatArray[i] = new Meat(
                _random.NextDouble() * 20 + 15, // 15-35 единиц пищи
                "Сочная говядина"
            );
        }

        return meatArray;
    }

    // Переопределяем ToString для лучшего отображения
    public override string ToString()
    {
        return $"🐂 Бык '{Name}' (Уровень: {Level}, Здоровье: {HealthPoints:F1})";
    }
}