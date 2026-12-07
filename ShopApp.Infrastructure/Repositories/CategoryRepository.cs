using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Infrastructure.Repositories
{
    public class CategoryRepository:ICategoryRepository
    {
        private readonly IAppDbContext _context;
        public CategoryRepository(IAppDbContext context)
        {
            _context = context;
        }

        public void AddCategory(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            if (category.Id <= 0)
            {
                throw new ArgumentException("Category ID must be greater than zero!");
            }

            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new ArgumentException("Category name cannot be empty!");
            }

            if (_context.Categories.Any(c => c.Id == category.Id))
            {
                throw new InvalidOperationException("Category with this ID already exists!");
            }

            if (_context.Categories.Any(c =>
                string.Equals(
                    c.CategoryName.Trim(),
                    category.CategoryName.Trim(),
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Category with this name already exists!");
            }

            _context.Categories.Add(category);
        }

        //public void UpdateCategory(Category category)
        //{
        //    int index = _context.Categories.FindIndex(c => c.Id == category.Id);
        //    if(index != -1)
        //    {
        //        _context.Categories[index] = category;
        //    }
        //}

        public void UpdateCategory(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            if (category.Id <= 0)
            {
                throw new ArgumentException("Category ID must be greater than zero!");
            }

            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new ArgumentException("Category name cannot be empty!");
            }

            int index = _context.Categories.FindIndex(c => c.Id == category.Id);

            if (index == -1)
            {
                throw new InvalidOperationException("Category not found!");
            }

            if (_context.Categories.Any(c =>
                c.Id != category.Id &&
                string.Equals(
                    c.CategoryName?.Trim(),
                    category.CategoryName.Trim(),
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Category with this name already exists!");
            }

            _context.Categories[index] = category;
        }

        //public void DeleteCategory(Category category)
        //{
        //    _context.Categories.Remove(category);
        //}
        public void DeleteCategory(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            var existingCategory = _context.Categories
                .FirstOrDefault(c => c.Id == category.Id);

            if (existingCategory == null)
            {
                throw new InvalidOperationException("Category not found!");
            }

            _context.Categories.Remove(existingCategory);
        }

        
        public Category? GetCategoryById(int categoryId)
        {
            return _context.Categories.FirstOrDefault(c => c.Id == categoryId);
        }

        public List<Category> GetAllCategories()
        {
            return _context.Categories.ToList();
        }

        //public bool CategoryExistsByName(string categoryName)
        //{
        //    return _context.Categories.Any(c=>string.Equals(c.CategoryName, categoryName, StringComparison.OrdinalIgnoreCase));
        //}

        public bool CategoryExistsByName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new ArgumentException("Category name cannot be empty!");
            }

            categoryName = categoryName.Trim();

            return _context.Categories.Any(c =>
                string.Equals(
                    c.CategoryName,
                    categoryName,
                    StringComparison.OrdinalIgnoreCase));
        }

        //public bool CategoryExistsByName(string categoryName, int categoryId)
        //{
        //    return _context.Categories.Any(c => c.Id!=categoryId && string.Equals(c.CategoryName, categoryName, StringComparison.OrdinalIgnoreCase));

        //}


        public bool CategoryExistsByName(string categoryName, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new ArgumentException("Category name cannot be empty!");
            }

            if (categoryId <= 0)
            {
                throw new ArgumentException("Category ID must be greater than zero!");
            }

            categoryName = categoryName.Trim();

            return _context.Categories.Any(c =>
                c.Id != categoryId &&
                string.Equals(
                    c.CategoryName,
                    categoryName,
                    StringComparison.OrdinalIgnoreCase));
        }

        public int GenerateCategoryId()
        {
            return _context.GenerateCategoryId();
        }
    }
}
