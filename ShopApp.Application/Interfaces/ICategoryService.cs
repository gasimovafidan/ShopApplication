using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Application.Interfaces
{
    public interface ICategoryService
    {
        void CreateCategory(string categoryName);
        Category UpdateCategory(int categoryId, string newName);
        void DeleteCategoryById(int categoryId);
        Category GetCategoryById(int categoryId);
        List<Category> SortCategoriesByName();
        List<Category> SearchCategoriesByName(string searchTerm);
        List<Category> GetAllCategories();
    }
}
