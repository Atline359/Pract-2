public class FoodItem : Item, IConsumable
{
    public string Name { get; }
    public string Description { get; }
    public double FoodValue { get; }

    public FoodItem(double foodValue, string name)
    {
        Name = name;
        Description = $"Восстанавливает {foodValue:F1} здоровья";
        FoodValue = foodValue;
        Weight = foodValue * 0.1; // Вес зависит от питательности
        InitialPrice = foodValue * 2;
    }

    public void Use(Player player)
    {
        player.ReceiveHealing((int)FoodValue);
    }

    public override string ToString()
    {
        return $"{Name} (+{FoodValue:F1} HP, Вес: {Weight:F1}кг)";
    }
}