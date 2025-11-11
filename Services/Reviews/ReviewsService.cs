using Microsoft.EntityFrameworkCore;
using RATI_SHOP.Common;
using RATI_SHOP.Data;
using RATI_SHOP.DTOs.Review;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Reviews;

public class ReviewsService : IReviewsService
{
    private readonly DataContext _context;

    public ReviewsService(DataContext context)
    {
        _context = context;
    }

    public async Task<Result> Create(CreateReviewRequest req, int userId)
    {
        Review review = new Review()
        {
            ProductId = req.ProductId,
            Content = req.Comment,
            Rate = req.Rate,
            UserId = userId
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> Edit(EditReviewRequest req)
    {
        var review = await _context.Reviews.FindAsync(req.ReviewId);

        if (review == null) return Result.Failure(404, "Review not found");

        review.Content = req.Comment;
        review.Rate = req.Rate;

        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> Delete(int id)
    {
        var review = await _context.Reviews.FindAsync(id);

        if (review == null) return Result.Failure(404, "Review not found");

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<List<Review>>> Get(int productId)
    {
        var reviews = await _context.Reviews
            .Where(e => e.ProductId == productId)
            .ToListAsync();

        return Result<List<Review>>.Success(reviews);
    }
}