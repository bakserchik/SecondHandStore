namespace SecondHandStore.Models;
public class Delivery
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public DateTime DeliveryDate { get; set; } = DateTime.Today;
    public string Notes { get; set; } = "";
}
