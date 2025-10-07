using Pb305OnionArchProductDemo.Application.Dtos;
using Pb305OnionArchProductDemo.Application.Interfaces;
using Pb305OnionArchProductDemo.Domain.Entities;
using Pb305OnionArchProductDemo.Domain.Interfaces;
using Pb305OnionArchProductDemo.Infrastructure.DataContext;
using Pb305OnionArchProductDemo.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pb305OnionArchProductDemo.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepostory _repostory;
         public CategoryService(ICategoryRepostory repostory)
        {
            _repostory = repostory;
        }

        public async Task<CategoryDto> AddCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var category = new Category
            {
                Name = createCategoryDto.Name,
                products = createCategoryDto.createproductdto.Select(aa => new Product
                {
                    Name = aa.Name,
                    Price = aa.Price,
                })
                .ToList()

            };
            var added = await _repostory.AddCategoryAsync(category);

            return new CategoryDto
            {
                Id = added.Id,
                Name = added.Name,
                productdtos = added.products
                         .Select(p => new ProductDto
                         {
                             Id = p.Id,
                             Name = p.Name,
                             Price = p.Price
                         })
                         .ToList()
            };
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _repostory.DeleteCategoryAsync(id);
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _repostory.GetAllAsync();

            var productDtos = categories.Select(p => new CategoryDto
            {
                Name = p.Name,
                Id = p.Id,
                productdtos = p.products.Select(xx => new ProductDto
                {
                    Name = xx.Name,
                    Price = xx.Price,
                    Id = xx.Id

                }).ToList()

            });
            
            return productDtos;
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _repostory.GetByIdAsync(id);
            if (category == null)
                throw new Exception("cannot be null");

            var CategoryDto = new CategoryDto
            {
                Name = category.Name,
                Id = category.Id,
                productdtos = category.products.Select(xx => new ProductDto
                {
                    Price = xx.Price,
                    Id = xx.Id,
                    Name = xx.Name,

                }).ToList()

            };
            return CategoryDto;
        }

        public async Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
            var update = new Category
            {
                Id = updateCategoryDto.Id,
                Name = updateCategoryDto.Name,
                products = updateCategoryDto.productdtos.Select(xx => new Product
                {
                    Price = xx.Price,
                    Id = xx.Id,
                    Name = xx.Name

                }).ToList()

            };
        }
    }
}
