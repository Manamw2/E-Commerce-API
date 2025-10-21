using e_commerce_API.Data;
using e_commerce_API.Models;
using e_commerce_API.Repositories.Interfaces;

namespace e_commerce_API.Repositories
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

