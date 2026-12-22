using SecondHandStore.Models;
namespace SecondHandStore.Services;

public class PricingService
{
    public decimal Calculate(Product product, Discount? discount = null)
        => discount is null ? product.GetSellingPrice() : discount.Apply(product.GetSellingPrice());
}
