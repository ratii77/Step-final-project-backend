namespace RATI_SHOP.DTOs.Review;

public class CreateReviewRequest
{
    public string Comment { get; set; }
    public int ProductId { get; set; }
    public int Rate { get; set; }
}