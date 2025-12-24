using System;

public class Wolf : Npc, IMele
{
    private readonly Meat[] _meatStack;
    private static readonly Random _random = new Random();

    // Добавляем конструктор
    public Wolf(string name) : base(name) // Вызываем конструктор базового класса
    {
        Level = 2;
        HealthPoints = 80.0;
        ExpGranted = 25.0;
        _meatStack = new Meat[_random.Next(1, 10)];
    }

    protected override double DoSomeDmg()
    {
        return 10.0 * Level + 5;
    }

    public double DoMeleDmg(double x, double y)
    {
        var distance = Math.Sqrt(Math.Pow(x - CurrentCoordinates.x, 2) + 
                                 Math.Pow(y - CurrentCoordinates.y, 2));

        if (distance > 2)
            return 0;

        return GetDamageWithLevelBonus();
    }
    
    public override object Loot()
    {
        base.Loot();
        
        for (var i = 0; i < _meatStack.Length; i++)
        {
            _meatStack[i] = new Meat(
                _random.NextDouble() * _random.Next(0, 50),
                "Сырое волчье мясо"
            );
        }

        return _meatStack;
    }
}