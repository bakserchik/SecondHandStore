namespace SecondHandStore.Models;

public abstract class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Size { get; set; } = "";
    public string Color { get; set; } = "";
    public string Condition { get; set; } = "Добрий";
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    protected Product() { }
    protected Product(string name, string category, string size, string color,
        string condition, decimal price, int quantity)
    {
        Name = name; Category = category; Size = size; Color = color;
        Condition = condition; Price = price; Quantity = quantity;
    }

    public abstract string GetProductType();
    public virtual decimal GetSellingPrice() => Price;
    public override string ToString() => $"{Name} ({Size}) — {GetSellingPrice():0.00} zł";
}
