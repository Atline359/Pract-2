public struct Meat
{
    public double FoodValue { get; private set; }
    public string Name { get; private set; }

    public Meat(double foodValue, string name)
    {
        FoodValue = foodValue;
        Name = name;
    }
    
    public override string ToString()
    {
        return $"{Name} ({FoodValue:F1} ед. пищи)";
    }
}