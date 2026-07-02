using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customers.DataAccessLayer.Context;
using Customers.DataAccessLayer.Entities;
using Customers.DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Customers.DataAccessLayer.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly CustomerDbContext _context;

        public CustomerRepository(CustomerDbContext context)
        {
            _context = context;
        }

        // Implementazione semplificata (simile a ProductRepository)
        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.ToListAsync();
        }
        
        public async Task<string> TryToGetCustomerIdByEmailAsync(string email)
        {
            string? customerId = "";
            try
            {
                customerId = (await _context.Customers.FirstOrDefaultAsync(c => c.Email == email)).Id;
                return customerId;
            }
            catch (NullReferenceException ex)
            {
                customerId = null;
                return customerId;
            }
        }
        
        public async Task<string> AddCustomerAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            try
            {
                await _context.SaveChangesAsync();
                return customer.Id;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            // Logica di aggiornamento (omessa per brevità, ma essenziale)
            _context.Entry(customer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCustomerAsync(Guid id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
