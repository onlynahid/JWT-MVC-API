using Pb305OnionArchProductDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pb305OnionArchProductDemo.Application.Dtos
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ProductDto> productdtos { get; set; }
    }
    public class CreateCategoryDto
    {
        public string Name { get; set; }
        public List<CreateProductDto> createproductdto { get; set; }
    }
    public class UpdateCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ProductDto> productdtos { get; set; }

    }


}
