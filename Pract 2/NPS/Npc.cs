using System;

public abstract class Npc
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public (double x, double y) CurrentCoordinates { get; set; } = (0, 0);
    public string Name { get; protected set; }
    public int Level { get; protected set; } = 1;
    public double HealthPoints { get; protected set; } = 100.0;
    public double ExpGranted { get; protected set; } = 30.0;
    
    public static int Count { get; set; } // Для счётчика NPC

    // Конструктор с именем
    protected Npc(string name)
    {
        Name = name;
        Count++;
    }

    public override string ToString()
    {
        return $"{Name} (Уровень: {Level}, Здоровье: {HealthPoints:F1})";
    }
    
    public virtual double GetExp()
    {
        if (!(HealthPoints == 0 || ExpGranted != 0))
            throw new MethodAccessException("Нельзя получить опыт за живого Npc!");

        var expForGet = ExpGranted;
        ExpGranted = 0;
        return expForGet;
    }
    
    protected abstract double DoSomeDmg();
    
    protected virtual double GetDamageWithLevelBonus()
    {
        return DoSomeDmg() * (1 + (Level - 1) * 0.1);
    }
    
    public virtual void LevelUp()
    {
        Level++;
        HealthPoints *= 1.15;
    }
    
    // Метод для получения урона
    public virtual bool TakeDamage(double damage)
    {
        if (HealthPoints - damage <= 0)
        {
            HealthPoints = 0;
            return false; // NPC умер
        }
        HealthPoints -= damage;
        return true; // NPC выжил
    }
    
    // Метод для получения добычи
    public virtual object Loot()
    {
        if (HealthPoints != 0)
            throw new MethodAccessException("Метод может быть вызван только для объекта с нулевым здоровьем!");
        
        return null;
    }
    
    // Статический метод для определения зоны агрессии (совместимый с C# 7.3)
    public static int AggressionArea(Npc npc, double playerX, double playerY)
    {
        // Используем метод расширения GetDistance
        var distance = npc.GetDistance(playerX, playerY);

        // Старый способ без pattern matching для C# 7.3
        if (distance > 40)
        {
            return 0; // Вне зоны агрессии
        }
        else if (distance > 10) // distance <= 40 уже проверено первым условием
        {
            return 1; // Средняя зона (дальняя атака)
        }
        else if (distance >= 0)
        {
            return 2; // Ближняя зона (ближняя атака)
        }
        else
        {
            throw new ArgumentOutOfRangeException("Дистанция не может быть отрицательной!");
        }
    }
}