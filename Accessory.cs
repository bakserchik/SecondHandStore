namespace SecondHandStore.Models;

public sealed class Accessory : Product
{
    public string Brand { get; set; } = "";
    public Accessory() { }
    public Accessory(string name, string category, string color, decimal price, int quantity, string brand)
        : base(name, category, "-", color, "Добрий", price, quantity) => Brand = brand;
    public override string GetProductType() => "Аксесуар";
}
