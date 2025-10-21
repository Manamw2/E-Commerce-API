using e_commerce_API.DTOs;
using e_commerce_API.Models;
using e_commerce_API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace e_commerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Retrieve a list of all customers
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomers()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync(asNoTracking: true);
            
            var customerDtos = customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone
            });

            return Ok(customerDtos);
        }

        /// <summary>
        /// Create a new customer
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CustomerDto>> CreateCustomer([FromBody] CreateCustomerDto createCustomerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if email already exists
            var existingCustomer = await _unitOfWork.Customers.GetFirstOrDefaultAsync(
                filter: c => c.Email == createCustomerDto.Email
            );
            
            if (existingCustomer != null)
            {
                return BadRequest(new { message = "A customer with this email already exists." });
            }

            var customer = new Customer
            {
                Name = createCustomerDto.Name,
                Email = createCustomerDto.Email,
                Phone = createCustomerDto.Phone
            };

            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            var customerDto = new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone
            };

            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.Id }, customerDto);
        }

        /// <summary>
        /// Retrieve details of a specific customer by their ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetCustomerById(int id)
        {
            var customer = await _unitOfWork.Customers.GetFirstOrDefaultAsync(
                filter: c => c.Id == id,
                asNoTracking: true
            );

            if (customer == null)
            {
                return NotFound(new { message = $"Customer with ID {id} does not exist." });
            }

            var customerDto = new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone
            };

            return Ok(customerDto);
        }
    }
}

