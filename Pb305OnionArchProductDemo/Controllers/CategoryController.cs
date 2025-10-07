using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;                            
using Pb305OnionArchProductDemo.Application.Dtos;
using Pb305OnionArchProductDemo.Application.Interfaces;
using Pb305OnionArchProductDemo.Application.Services;
using Pb305OnionArchProductDemo.Domain.Entities;
using Pb305OnionArchProductDemo.Infrastructure.DataContext;
namespace Pb305OnionArchProductDemo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService )
        {
            _categoryService = categoryService;

        }
        [HttpGet]
       public async Task<IActionResult> GetAllAsync()
        {
            var categories = await _categoryService.GetAllAsync();
            return Ok(categories);
        }
        [HttpGet("productId")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var getbyid =  await _categoryService.GetByIdAsync(id);
            return Ok(getbyid);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateCategory([FromBody]UpdateCategoryDto updateCategoryDto)
        {
            var update = _categoryService.UpdateCategoryAsync(updateCategoryDto);
            return Ok(update);
        }
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] CreateCategoryDto createCategoryDto)
        {
            var create = _categoryService.AddCategoryAsync(createCategoryDto);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = create.Id }, create);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            return NoContent();
        }
    }
}
