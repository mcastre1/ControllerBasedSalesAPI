using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using SalesAPI.Data;
using SalesAPI.Models;
using SalesAPI.Dtos;
using Microsoft.AspNetCore.Authorization;
using SalesAPI.Filters;
using SalesAPI.Constants;

namespace SalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ServiceFilter(typeof(ValidateAntiforgeryTokenFilter))]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Customers
        [HttpGet]
        [Authorize(Roles = AppRoles.Admin + ", " + AppRoles.SalesRep)]
        public async Task<ActionResult> GetCustomers()
        {
            var customers = await _context.Customers.ToListAsync();
            return Ok(customers);
        }

        // GET: api/Customers/5
        [HttpGet("{id}")]
        [Authorize(Roles = AppRoles.Admin + ", " + AppRoles.SalesRep)]
        public async Task<ActionResult> GetCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }

        // POST: api/Customers
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.SalesRep)]
        public async Task<ActionResult> CreateCustomer(CustomerCreateDto customer)
        {
            var newCustomer = new Customer
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Phone = customer.Phone,
                Email = customer.Email
            };

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCustomer), new { id = newCustomer.Id }, customer);
        }

        // PUT: api/Customers/5
        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult> UpdateCustomer(int id, CustomerPutDto customerdto)
        {
            var existingCustomer = await _context.Customers.FindAsync(id);
            
            if (existingCustomer == null)
            {
                return NotFound();
            }

            existingCustomer.Email = customerdto.Email;
            existingCustomer.FirstName = customerdto.FirstName;
            existingCustomer.LastName = customerdto.LastName;
            existingCustomer.Phone = customerdto.Phone;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Customers/5
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
