using System;


public abstract class Item
{
    public Guid Id { get; protected set; }
    
    public double Weight { get; protected set; }
    
    public double InitialPrice { get; protected set; }
    
    // Конструктор для инициализации
    protected Item()
    {
        Id = Guid.NewGuid();
    }
}