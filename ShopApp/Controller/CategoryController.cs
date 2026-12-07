using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Controller
{
    public class CategoryController
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public void CreateCategory(string categoryName)
        {
            _categoryService.CreateCategory(categoryName);
        }

        public Category UpdateCategory(int categoryId, string newName)
        {
           return _categoryService.UpdateCategory(categoryId, newName);
        }

        public void DeleteCategoryById(int categoryId)
        {
            _categoryService.DeleteCategoryById(categoryId);
        }

        public Category GetCategoryById(int categoryId)
        {
            return _categoryService.GetCategoryById(categoryId);
        }

        public List<Category> SortCategoriesByName()
        {
            return _categoryService.SortCategoriesByName();
        }

        public List<Category> SearchCategoriesByName(string searchTerm)
        {
            return _categoryService.SearchCategoriesByName(searchTerm);
        }

        public List<Category> GetAllCategories()
        {
            return _categoryService.GetAllCategories();
        }
    }
}
