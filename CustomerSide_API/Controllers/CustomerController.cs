using CustomerSide_API.Models;
using CustomerSide_API.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomerSide_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private ICustomerRepository _repo;

        public CustomerController(ICustomerRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetAll()
        {
            var cust = await _repo.GetAll();
            return Ok(cust);
        }
        [HttpPost]
        public async Task<ActionResult<Customer>> AddCustomer([FromBody] Customer customer)
        {
            await _repo.AddCustomer(customer);
            return Ok();
        }
        [HttpDelete]
        public async Task DeleteCustomer([FromBody]int id)
        {
            await _repo.DeleteById(id);
        }
        [HttpGet("{email}")]
        public async Task<ActionResult<Customer>> GetCustomerByEmail([FromRoute]string email)
        {
            var cust = await _repo.GetByEmail(email);
            return Ok(cust);
        }
    }
}
