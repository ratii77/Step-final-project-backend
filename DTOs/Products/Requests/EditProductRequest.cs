namespace RATI_SHOP.DTOs.Products.Requests;

public class EditProductRequest
{
    public int ProductId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public double? Price { get; set; }
    public string? Image { get; set; }
    public int? CategoryId { get; set; }
}