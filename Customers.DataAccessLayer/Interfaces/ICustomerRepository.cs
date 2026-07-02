using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customers.DataAccessLayer.Entities;

namespace Customers.DataAccessLayer.Interfaces
{
    public interface ICustomerRepository
    {
        // CRUD base
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<string> TryToGetCustomerIdByEmailAsync(string email);
        Task<string> AddCustomerAsync(Customer customer);
        Task<bool> UpdateCustomerAsync(Customer customer);
        Task<bool> DeleteCustomerAsync(Guid id);
    }
}
