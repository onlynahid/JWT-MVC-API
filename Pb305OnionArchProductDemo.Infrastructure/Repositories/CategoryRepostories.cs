using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Pb305OnionArchProductDemo.Domain.Entities;
using Pb305OnionArchProductDemo.Domain.Interfaces;
using Pb305OnionArchProductDemo.Infrastructure.DataContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Pb305OnionArchProductDemo.Infrastructure.Repositories
{
    public class CategoryRepostories : ICategoryRepostory
    {
        private readonly AppDbContext _context;

        public CategoryRepostories(AppDbContext context)
        {
            _context = context;
        }


        public async Task<Category> AddCategoryAsync(Category category)
        {
            var entityEntry = await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return entityEntry.Entity;
            
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if(category != null)
            {
                _context.Remove(category);
               await _context.SaveChangesAsync();
                return;
            }

        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var categories =  await _context.Categories
                .Include(aa=>aa.products)
                  .ToListAsync();
          await  _context.SaveChangesAsync();
            return categories;
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            var category = await _context.Categories
                .Include(aa=>aa.products)
                .FirstOrDefaultAsync(x=>x.Id==id);
            return category;

        }

        public async Task UpdateCategoryAsync(Category category)
        {
            var existingcategory = _context.Categories.FirstOrDefault(x=>x.Id==category.Id);
            if(existingcategory == null)
            {
                throw new Exception($"Category Not found given {category.Id}");
            }
            _context.Categories.Update(category);
           await _context.SaveChangesAsync();
        }
    }
}
