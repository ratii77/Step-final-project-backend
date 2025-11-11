using RATI_SHOP.DTOs.Products.Responses;

namespace RATI_SHOP.DTOs.Carts;

public class CartResponse
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public ProductResponse Product { get; set; }
}