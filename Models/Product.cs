namespace RATI_SHOP.Models;

public class Product
{
    public int Id { get; set; }

    public string Title { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public string Image { get; set; }

    public Category Category { get; set; }
    public int CategoryId { get; set; }

    public List<Review> Reviews { get; set; } = new List<Review>();
    public List<CartItem> Items { get; set; } = new List<CartItem>();
}