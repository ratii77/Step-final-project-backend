using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RATI_SHOP.DTOs.Products.Requests;
using RATI_SHOP.Services.Products;

namespace RATI_SHOP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService _productsService;

        public ProductsController(IProductsService productsService) => _productsService = productsService;

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateProductRequest req)
        {
            try
            {
                var result = await _productsService.Create(req);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPut("edit")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(EditProductRequest req)
        {
            try
            {
                var result = await _productsService.Edit(req);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpDelete("delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int productId)
        {
            try
            {
                var result = await _productsService.Delete(productId);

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
                var result = await _productsService.GetAll();

                return StatusCode(result.Status, result.Value);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("filter")]
        public async Task<IActionResult> Filter(FilterProductsRequest req)
        {
            try
            {
                var result = await _productsService.Filter(req);

                return StatusCode(result.Status, result.Value);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("details/{productId}")]
        public async Task<IActionResult> GetDetails(int productId)
        {
            try
            {
                var result = await _productsService.GetDetails(productId);

                return StatusCode(result.Status, result.Value);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}