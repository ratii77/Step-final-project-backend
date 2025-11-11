namespace RATI_SHOP.DTOs.Products.Requests;

public class CreateProductRequest
{
    public string Title { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public string Image { get; set; }
    public int CategoryId { get; set; }
}