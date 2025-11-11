namespace RATI_SHOP.DTOs.Products.Responses;

public class ProductResponse
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public string Image { get; set; }
}