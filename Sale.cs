namespace SecondHandStore.Models;
public class Sale
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    public string CustomerName { get; set; } = "Гість";
}
