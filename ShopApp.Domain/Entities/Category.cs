using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Domain.Entities
{
    public sealed class Category:BaseEntity
    {
        public string CategoryName { get; set; }
        public Category(int id, string categoryName):base(id)
        {
            CategoryName = categoryName;
        }
    }
}
