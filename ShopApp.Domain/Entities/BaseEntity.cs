using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Domain.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; }
        public DateTime CreatedAt { get; }

        protected BaseEntity(int id)
        {
            Id = id;
            CreatedAt = DateTime.Now;
        }
    }
}
