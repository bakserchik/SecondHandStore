namespace SecondHandStore.Models;

public sealed class Accessory : Product
{
    public string Brand { get; set; } = "";
    public Accessory() { }
    public Accessory(string name, string category, string color, decimal price, int quantity, string brand)
        : base(name, category, "-", color, "Dobry", price, quantity) => Brand = brand;
    public override string GetProductType() => "Akcesorium";
}
