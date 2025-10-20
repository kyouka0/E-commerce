using Castle.Components.DictionaryAdapter.Xml;
using E_commerce.AppDb;
using E_commerce.DTO;
using E_commerce.Models;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.Repository.Customerr
{
    public class CustometRepo 
    {
        //private readonly AppDbContext _context;
        //public CustometRepo(AppDbContext appDbContext)
        //{
        //    _context = appDbContext;
        //}
        //public async Task<CustomerDTO> AddCustomer(CustomerDTO customerDTO)
        //{
        //    Customer customer = new Customer
        //    {
        //        Name = customerDTO.Name,
        //        Email = customerDTO.Email,
        //        Phone = customerDTO.Phone,
        //        Password = customerDTO.Password,
        //        ConfirmePassword = customerDTO.ConfirmePassword,
        //        CustomerProfile = new CustomerProfile
        //        {
        //            Address = customerDTO.CustomerProfileDTO.Address,
        //            Age = customerDTO.CustomerProfileDTO.Age,

        //        }

        //    };
        //    await _context.customers.AddAsync(customer);
        //    await _context.SaveChangesAsync();
        //    return customerDTO;

        //}
        //public async Task<bool> DeleteCustomer(int id)
        //{
        //    var customer = await _context.customers.FindAsync(id);
        //    if (customer != null)
        //    {
        //        _context.customers.Remove(customer);
        //        await _context.SaveChangesAsync();
        //    }
        //    return false;

        //}



        //public async Task<Customer> GetCustomerById(int id)
        //{
        //    //var customer = _context.customers.Find(id);
        //    // _context.Entry(customer)
        //    //    .Collection(e=> e.orders)
        //    //    .Load();
        //    //return customer;  



        //    //var customer = await _context.customers
        //    //    .Include(c => c.CustomerProfile)
        //    //    .FirstOrDefaultAsync(c => c.Id == id);
        //    //if (customer == null)
        //    //    return null;
        //    //return  customer;


        //    var customer = _context.customers.Find(id);
        //    var order = customer.orders;
        //    var total = order.Sum(e => e.TotalAmount);
        //    return customer;


        //}

        //public async Task<Customer> UpdateCustomer(int id, CustomerDTO customerDTO)
        //{
        //    var customer = await _context.customers.FindAsync(id);
        //    if (customer != null)
        //    {
        //        customer.Email = customerDTO.Email;
        //        customer.Name = customerDTO.Name;
        //        customer.Phone = customerDTO.Phone;
        //        customer.Password = customerDTO.Password;
        //        customer.ConfirmePassword = customerDTO.ConfirmePassword;
        //        customer.CustomerProfile.Address = customerDTO.CustomerProfileDTO.Address;
        //        customer.CustomerProfile.Age = customerDTO.CustomerProfileDTO.Age;
        //    }
        //    _context.customers.Update(customer);
        //    await _context.SaveChangesAsync();
        //    return customer;
        //}
        //List<Customer> ICustomer.GetAllCustomers()
        //{
        //    var customer = _context.customers.Include(x => x.orders)
        //            .Select(e => new CustomerDTO
        //            {
        //                Name = e.Name,
        //                Email = e.Email,
        //                Phone = e.Phone,
        //                oredrdto = e.orders.Select(o => new OredrDTO
        //                {
        //                    OrderDate = o.OrderDate,
        //                    TotalAmount = o.TotalAmount
        //                }).ToList()
        //            }
        //            ).ToList();





        //    return customer;
    //    }

    }
}
