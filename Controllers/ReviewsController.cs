using Microsoft.AspNetCore.Authorization;
using RATI_SHOP.Services.Reviews;
using Microsoft.AspNetCore.Mvc;
using RATI_SHOP.DTOs.Review;
using RATI_SHOP.Common;

namespace RATI_SHOP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewsService _reviewsService;

        public ReviewsController(IReviewsService reviewsService) => _reviewsService = reviewsService;

        [HttpPost("create"), Authorize]
        public async Task<IActionResult> Create(CreateReviewRequest req)
        {
            try
            {
                var userId = this.GetUserId();

                var result = await _reviewsService.Create(req, userId);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPut("edit"), Authorize]
        public async Task<IActionResult> Edit(EditReviewRequest req)
        {
            try
            {
                var result = await _reviewsService.Edit(req);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpDelete("delete/{reviewId}"), Authorize]
        public async Task<IActionResult> Delete(int reviewId)
        {
            try
            {
                var result = await _reviewsService.Delete(reviewId);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> Get(int productId)
        {
            try
            {
                var result = await _reviewsService.Get(productId);

                return StatusCode(result.Status, result.Value);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}