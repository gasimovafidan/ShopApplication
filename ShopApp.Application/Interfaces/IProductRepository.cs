using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Application.Interfaces
{
    public interface IProductRepository
    {
        void DeleteProductsByCategoryId(int categoryId);

    }
}
