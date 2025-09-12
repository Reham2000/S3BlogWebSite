using Blog.Core.DTos;
using Blog.Core.Interfaces;
using Blog.Core.Models;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        // DI
        private readonly AppDbContext _context;
        public CategoryService (AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            // get all from Categories Table
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id); // PK
            //return await _context.Categories.FirstAsync(c => c.Id == id); 
            //return await _context.Categories.LastAsync(c => c.Id == id); 
            //return await _context.Categories.SingleAsync(c => c.Id == id);
            //return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            //return await _context.Categories.LastOrDefaultAsync(c => c.Id == id);
            //return await _context.Categories.SingleOrDefaultAsync(c => c.Id == id);
        }
        public async Task<Category> CreateAsync(CategoryDTo category)
        {
            // Convert CategoryDTo To Category
            var Category = new Category
            {
                Name = category.Name,
            };
            // Add To DB
            await _context.Categories.AddAsync(Category);
            // save
            await _context.SaveChangesAsync();
            // Return
            return Category;
        }
        public async Task<bool> UpdateAsync(int id, CategoryDTo category)
        {
            // get old data from DB
            var Category = await GetByIdAsync(id);
            if(Category is null)
                return false;
            // set new Data
            Category.Name = category.Name;
            _context.Categories.Update(Category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(CategoryDTo category)
        {
            var Category = await GetByIdAsync(category.Id);
            if (Category is null)
                return false;
            Category.Name = category.Name;
            _context.Categories.Update(Category);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var Category = await GetByIdAsync(id);
            if(Category is null)
                return false;
            _context.Categories.Remove(Category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
