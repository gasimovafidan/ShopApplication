using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Application.Interfaces
{
    public interface ICategoryRepository
    {
        int GenerateCategoryId();
        void AddCategory(Category category);
        void UpdateCategory(Category category);

        void DeleteCategory(Category category);
        Category? GetCategoryById(int categoryId);

        List<Category> GetAllCategories();

        bool CategoryExistsByName(string categoryName);
        bool CategoryExistsByName(string categoryName, int categoryId);
    }
}
