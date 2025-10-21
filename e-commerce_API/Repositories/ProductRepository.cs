using e_commerce_API.Data;
using e_commerce_API.Models;
using e_commerce_API.Repositories.Interfaces;

namespace e_commerce_API.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

