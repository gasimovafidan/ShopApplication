using ShopApp.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Infrastructure.Repositories
{
    public class ProductRepository:IProductRepository
    {
        private readonly IAppDbContext _context;
        public ProductRepository(IAppDbContext context)
        {
            _context = context;
        }
        public void DeleteProductsByCategoryId(int categoryId)
        {
            _context.Products.RemoveAll(p => p.Category.Id == categoryId);
        }
    }
}
