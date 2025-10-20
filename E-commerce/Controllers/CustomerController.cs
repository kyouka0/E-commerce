using E_commerce.DTO;
using E_commerce.Repository.Customerr;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomer _repo;
        public CustomerController(ICustomer customer)
        {
            _repo = customer;
        }


        [HttpPost]
        public async Task<IActionResult> AddCustomer([FromBody] CustomerDTOPasssword customerDTO)
        {
            if (customerDTO == null)
            {
                return BadRequest("Customer data is null.");
            }
            await _repo.AddCustomer(customerDTO);
            return Created();
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var customers = _repo.GetAllCustomers();
            return Ok(customers);
        }
        [HttpGet("id")]
        public IActionResult GetById(int id) 
        {
        var customer = _repo.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound($"Customer with ID {id} not found.");
            }
            return Ok(customer);
        }
        [HttpPut()]
        public async Task<IActionResult> UpdateCustomer(int id,  CustomerDTO customerDTO)
        {
            if (customerDTO == null)
            {
                return BadRequest("Customer data is null.");
            }
            await _repo.UpdateCustomer(id, customerDTO);
            return NoContent();
        }
        [HttpDelete]
        public IActionResult DeleteCustomer(int id)
        {
            
            var customer= _repo.DeleteCustomer(id);
            
            return NoContent();
        }
    }
}
