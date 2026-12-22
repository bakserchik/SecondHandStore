namespace SecondHandStore.Models;

public sealed class Clothing : Product
{
    public string Material { get; set; } = "";
    public string Season { get; set; } = "";

    public Clothing() { }
    public Clothing(string name, string category, string size, string color,
        string condition, decimal price, int quantity, string material, string season)
        : base(name, category, size, color, condition, price, quantity)
    { Material = material; Season = season; }

    public override string GetProductType() => "Odzież";
}
