using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Application.Interfaces
{
    public interface IAppDbContext
    {
        List<Category> Categories { get; }
        List<Product> Products { get; }

        int GenerateCategoryId();
        int GenerateProductId();
    }
}
