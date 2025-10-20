using E_commerce.DTO;
using E_commerce.Models;

namespace E_commerce.Repository.Customerr
{
    public interface ICustomer
    {
    
        List<CustomerDTO> GetAllCustomers();
        Task<CustomerDTO> GetCustomerById(int id);
        Task AddCustomer(CustomerDTOPasssword customerDTO);
        Task UpdateCustomer(int id, CustomerDTO customerDTO);
        Task DeleteCustomer(int id);

    }
}
