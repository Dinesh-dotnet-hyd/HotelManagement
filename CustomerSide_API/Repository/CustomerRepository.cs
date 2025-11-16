using CustomerSide_API.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerSide_API.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;
        public CustomerRepository(AppDbContext context)
        {
            _context = context;         }

        public async Task AddCustomer(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();

        }

        public async Task DeleteById(int id)
        {
            var res = await _context.Customers.FirstOrDefaultAsync(x=>x.Id == id);
            _context.Customers.Remove(res);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            var res = await _context.Customers.ToListAsync();
            return res; 
        }

        public async Task<Customer> GetByEmail(string email)
        {
            var res = await _context.Customers.FirstOrDefaultAsync(x=>x.Email == email);
            return res;
        }
    }
}
