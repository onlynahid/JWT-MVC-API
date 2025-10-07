using Pb305OnionArchProductDemo.Application.Dtos;
using Pb305OnionArchProductDemo.Application.Interfaces;
using Pb305OnionArchProductDemo.Domain.Entities;
using Pb305OnionArchProductDemo.Domain.Interfaces;
using Pb305OnionArchTagDemo.Application.Interfaces;

namespace Pb305OnionArchProductDemo.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ITagService _tagService;

    public ProductService(IProductRepository productRepository, ITagService tagService)
    {
        _productRepository = productRepository;
        _tagService = tagService;
    }

    public async Task<ProductDto> AddProductAsync(CreateProductDto createProductDto)
    {
        // Validate tags exist before creating the product
        if (createProductDto.TagIds != null && createProductDto.TagIds.Any())
        {
            foreach (var tagId in createProductDto.TagIds)
            {
                var tag = await _tagService.GetTagByIdAsync(tagId);
                if (tag == null)
                {
                    throw new InvalidOperationException($"Tag with ID {tagId} does not exist.");
                }
            }
        }

        var product = new Product
        {
            CategoryId = createProductDto.CategoryId,
            Name = createProductDto.Name,
            Price = createProductDto.Price,
            ProductTags = createProductDto.TagIds?.Select(tagId => new ProductTag
            {
                TagId = tagId
            }).ToList() ?? new List<ProductTag>()
        };

        var createdProduct = await _productRepository.AddProductAsync(product);

        return new ProductDto
        {
            Id = createdProduct.Id,
            Name = createdProduct.Name,
            Price = createdProduct.Price,
            CategoryId = createdProduct.CategoryId,
            Tags = product.ProductTags?.Select(pt => new TagDto 
            { 
                Id = pt.TagId 
            }).ToList()
        };
    }

    public async Task DeleteProductAsync(int id)
    {
        await _productRepository.DeleteProductAsync(id);
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllProductsAsync();

        var productDtos = products.Select(p => new ProductDto
        {
            CategoryId = p.CategoryId,
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Tags = p.ProductTags?.Select(pt => new TagDto
            {
                Id = pt.Tag == null ? 0 : pt.Tag.Id,
                Name = pt.Tag == null ? string.Empty : pt.Tag.Name
            }).ToList() ?? new List<TagDto>()
        });

        return productDtos;
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetProductByIdAsync(id);

        if (product == null)
            return null;           

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId,
            Tags = product.ProductTags?.Select(pt => new TagDto
            {
                Id = pt.Tag == null ? 0 : pt.Tag.Id,
                Name = pt.Tag == null ? string.Empty : pt.Tag.Name
            }).ToList() ?? new List<TagDto>()
        };

        return productDto;
    }

    public async Task UpdateProductAsync(UpdateProductDto updateProductDto)
    {
        // Validate new tags exist before updating
        if (updateProductDto.NewTagIds != null && updateProductDto.NewTagIds.Any())
        {
            foreach (var tagId in updateProductDto.NewTagIds)
            {
                var tag = await _tagService.GetTagByIdAsync(tagId);
                if (tag == null)
                {
                    throw new InvalidOperationException($"Tag with ID {tagId} does not exist.");
                }
            }
        }

        var product = new Product
        {
            Id = updateProductDto.Id,
            Name = updateProductDto.Name,
            Price = updateProductDto.Price,
            ProductTags = updateProductDto.NewTagIds?.Select(tagId => new ProductTag
            {
                TagId = tagId
            }).ToList() ?? new List<ProductTag>()
        };

        await _productRepository.UpdateProductAsync(product);
    }

    public Task RemoveTagsFromProductAsync(RemoveTagsFromProductDto removeTagsFromProductDto)
    {
        return _productRepository.RemoveTagsFromProductAsync(removeTagsFromProductDto.ProductId, removeTagsFromProductDto.TagIds);
    }

}