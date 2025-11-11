using RATI_SHOP.Common;
using RATI_SHOP.DTOs.Review;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Reviews;

public interface IReviewsService
{
    Task<Result> Create(CreateReviewRequest req, int userId);
    Task<Result> Edit(EditReviewRequest req);
    Task<Result> Delete(int id);
    Task<Result<List<Review>>> Get(int productId);
}