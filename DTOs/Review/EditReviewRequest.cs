namespace RATI_SHOP.DTOs.Review;

public class EditReviewRequest
{
    public string Comment { get; set; }
    public int ReviewId { get; set; }
    public int Rate { get; set; }
}