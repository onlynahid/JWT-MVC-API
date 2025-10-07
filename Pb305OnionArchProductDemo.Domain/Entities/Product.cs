namespace Pb305OnionArchProductDemo.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public ICollection<ProductTag> ProductTags { get; set; } = [];
    public Category category { get; set; }
    public int CategoryId { get; set; }
}