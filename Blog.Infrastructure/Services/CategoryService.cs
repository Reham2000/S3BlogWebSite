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
        // connect to database  DI
        private readonly AppDbContext _context;
        public CategoryService (AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var Categories = await _context.Categories.ToListAsync();
            //var Categories = _context.Categories.Select(cat => new Category
            //{
            //    Name = cat.Name,
            //    Id = cat.Id,
            //    Posts = cat.Posts

            //});
            return Categories;
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            // return single element  one row
            //var Category = await _context.Categories.SingleOrDefaultAsync();
            // get first result  if null return null
            //var Category = await _context.Categories.FirstOrDefaultAsync();
            // get last result  if null return null
            //var Category = await _context.Categories.LastOrDefaultAsync();
            var Category = await _context.Categories.FindAsync(id);
            return Category;
        }
        public async Task<Category> CreateAsync(CategoryDTo category)
        {
            // convert DTo To Database Model
            var NewCategory = new Category
            {
                Name = category.Name
            };
            // add data to database  [add in background]
            await _context.Categories.AddAsync(NewCategory);
            // save in database
            await _context.SaveChangesAsync();
            return NewCategory;
        }
        public async Task<bool> UpdateAsync(int id, CategoryDTo category)
        {
            // get item to update
            var Category = await GetByIdAsync(id);
            if(Category is null)
                return false;
            // set new values
            Category.Name = category.Name;

            // save in database
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(CategoryDTo category)
        {
            // get item
            var Category = await GetByIdAsync(category.Id);
            // validate if null not updated
            if(Category is null) return false;
            // set new values
            Category.Name = category.Name;
            // save 
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            // get item
            var Category = await GetByIdAsync(id);
            // validate if null not deleted
            if(Category is null) return false;
            // delete item
            _context.Categories.Remove(Category);
            // Save in database
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
