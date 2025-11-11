using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RATI_SHOP.Services.Categories;

namespace RATI_SHOP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService _categoriesService;

        public CategoriesController(ICategoriesService categoriesService) => _categoriesService = categoriesService;

        [HttpPost("create/{name}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(string name)
        {
            try
            {
                var result = await _categoriesService.Create(name);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPut("edit/{categoryId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(string name, int categoryId)
        {
            try
            {
                var result = await _categoriesService.Edit(name, categoryId);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpDelete("delete/{categoryId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(int categoryId)
        {
            try
            {
                var result = await _categoriesService.Delete(categoryId);

                return StatusCode(result.Status, result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet()]
        public async Task<IActionResult> Get()
        {
            try
            {
                var result = await _categoriesService.GetAll();

                return StatusCode(result.Status, result.Value);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}