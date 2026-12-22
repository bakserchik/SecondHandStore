namespace SecondHandStore.Models;

public class Discount
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Percentage { get; set; }
    public decimal Apply(decimal price)
    {
        if (Percentage < 0 || Percentage > 100) throw new ArgumentOutOfRangeException(nameof(Percentage));
        return Math.Round(price * (1 - Percentage / 100m), 2);
    }
}
