using E_commerce.AppDb;
using E_commerce.DTO;
using E_commerce.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.Repository.Customerr
{
    public class CustomerRepoClass : ICustomer
    {
        private readonly AppDbContext _context;
        public CustomerRepoClass(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddCustomer(CustomerDTOPasssword customerDTO)
        {
            Customer customer = new Customer()
            {
                Name = customerDTO.Name,
                Email = customerDTO.Email,
                Phone = customerDTO.Phone,
                Password = customerDTO.Password,
                ConfirmePassword = customerDTO.ConfirmePassword,

            };
            await _context.customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

     

        public async Task DeleteCustomer(int id)
        {
            var customer = _context.customers.FirstOrDefault(x=>x.CustomerId==id);
           
                if (customer != null) {
                _context.customers.Remove(customer);
                _context.SaveChangesAsync();
            }
            
        }

        public List<CustomerDTO> GetAllCustomers()
        {
           var customers = _context.customers.Select(c => new CustomerDTO
            {
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                oredrdto = c.orders.Select(o => new OredrDTO
                {
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount
                }).ToList()
            }).ToList();
            return customers;
        }

        public async Task<CustomerDTO> GetCustomerById(int id)
        {
           var customer =  _context.customers.Include(e=>e.orders).FirstOrDefault(e=>e.CustomerId == id);
            if(customer == null)
            {
                return null;
            }
            CustomerDTO customerDTO = new CustomerDTO()
            {
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
                oredrdto = customer.orders.Select(o => new OredrDTO
                {
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount
                }).ToList()
            };
            return customerDTO;
        }

   

        public async Task<object?>UpdateCustomer(int id, CustomerDTO customerDTO)
        {
            var customer = await _context.customers.FindAsync(id);
            if (customer == null)
            {
                return null;
            }   
            customer.Name = customerDTO.Name;
            customer.Email = customerDTO.Email;
            customer.Phone = customerDTO.Phone;
            customer.Password = customerDTO.Password;
            customer.ConfirmePassword = customerDTO.ConfirmePassword;

            await _context.SaveChangesAsync();
            return new { id, customer };
        }

        Task ICustomer.UpdateCustomer(int id, CustomerDTO customerDTO)
        {
            return UpdateCustomer(id, customerDTO);
        }
    }
}
