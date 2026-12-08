using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;
using ShopApp.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Application.Services
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        public CategoryService(ICategoryRepository categoryRepository, IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        public void CreateCategory(string categoryName)
        {
            //if (string.IsNullOrWhiteSpace(categoryName))
            //{
            //    throw new ArgumentException("Category cannot be empty!");
            //}
            categoryName=ValidateCategoryName(categoryName);
            categoryName = FormatCategoryName(categoryName);
            if (_categoryRepository.CategoryExistsByName(categoryName))
            {
                throw new AlreadyExistsException("Category already exists!");
            }
            
            Category category= new Category(_categoryRepository.GenerateCategoryId(),categoryName);
            _categoryRepository.AddCategory(category);
        }

        public void DeleteCategoryById(int categoryId)
        {
            if (categoryId <= 0)
            {
                throw new ValidationException("Invalid category id (Category Id must be greater than 0!)");
            }
            var category = _categoryRepository.GetCategoryById(categoryId);
            if (category == null)
            {
                throw new NotFoundException($"Category with ID {categoryId} was not found.");
            }
            _productRepository.DeleteProductsByCategoryId(categoryId);

            _categoryRepository.DeleteCategory(category);
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepository.GetAllCategories();
        }

        public Category GetCategoryById(int categoryId)
        {
            if(categoryId <= 0)
            {
                throw new ValidationException("Invalid category id (Category Id must be greater than 0!)");
            }
            var category = _categoryRepository.GetCategoryById(categoryId);
            if (category == null)
            {
                throw new NotFoundException($"Category with ID {categoryId} was not found.");
            }
            return category;
        }

        public List<Category> SearchCategoriesByName(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                throw new ValidationException("Invalid search term");
            }
            searchTerm = searchTerm.Trim();
            return _categoryRepository.GetAllCategories().Where(c=>c.CategoryName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Category> SortCategoriesByName()
        {
            return _categoryRepository.GetAllCategories().OrderBy(c=>c.CategoryName).ToList();
        }

        public Category UpdateCategory(int categoryId, string newName)
        {
            if (categoryId <= 0) throw new ValidationException("Category Id must be greater than 0!");

            var category = _categoryRepository.GetCategoryById(categoryId);

            if (category == null) throw new NotFoundException($"Category with ID {categoryId} was not found.");

            newName = ValidateCategoryName(newName);

            newName = FormatCategoryName(newName);

            if (string.Equals(category.CategoryName, newName, StringComparison.Ordinal))
                return category;

            if (_categoryRepository.CategoryExistsByName(newName, categoryId))
                throw new AlreadyExistsException("A category with this name already exists!");

            category.CategoryName = newName;

            _categoryRepository.UpdateCategory(category);

            return category;
        }

        private string ValidateCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                throw new ValidationException("Category name cannot be empty!");

            categoryName = categoryName.Trim();

            if (categoryName.Length < 2 || categoryName.Length > 50)
                throw new ValidationException("Category name must be between 2 and 50 characters!");

            if (!categoryName.Any(char.IsLetter))
                throw new ValidationException("Category name must contain at least one letter!");

            if (categoryName.Any(char.IsDigit))
                throw new ValidationException("Category name cannot contain numbers!");

            if (categoryName.Any(c => !char.IsLetter(c) && c != ' ' && c != '&'))
                throw new ValidationException("Category name cannot contain special characters!");

            return categoryName;
        }


        private string FormatCategoryName(string categoryName)
        {
            return System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(categoryName.ToLower());
        }
    }
}
