using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RATI_SHOP.Common;
using RATI_SHOP.DTOs.Carts;
using RATI_SHOP.Services.Carts;

namespace RATI_SHOP.Controllers
{
    [ApiController, Authorize]
    [Route("api/[controller]")]
    public class CartsController : ControllerBase
    {
        private readonly ICartsService _cartsService;

        public CartsController(ICartsService cartsService) => _cartsService = cartsService;

        [HttpPost("create/{productId}")]
        public async Task<IActionResult> Create(int productId)
        {
            try
            {
                var userId = this.GetUserId();

                var result = await _cartsService.Create(productId, userId);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Create()
        {
            try
            {
                var userId = this.GetUserId();

                var result = await _cartsService.Checkout(userId);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Edit(EditCartRequest req)
        {
            try
            {
                var result = await _cartsService.Edit(req);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpDelete("delete/{itemId}")]
        public async Task<IActionResult> Delete(int itemId)
        {
            try
            {
                var result = await _cartsService.Delete(itemId);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet()]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var userId = this.GetUserId();

                var result = await _cartsService.Get(userId);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}