using CustomerSide_API.Models;

namespace CustomerSide_API.Repository
{
    public interface ICustomerRepository
    {
        public Task<IEnumerable<Customer>> GetAll();
        public Task<Customer> GetByEmail(string email);
        public Task DeleteById(int id);
        public Task AddCustomer(Customer customer);
    }
}
