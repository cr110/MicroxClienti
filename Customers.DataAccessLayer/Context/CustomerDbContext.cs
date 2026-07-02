using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Customers.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Customers.DataAccessLayer.Configurations;

namespace Customers.DataAccessLayer.Context
{
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options)
        : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Applica la configurazione del seed
            modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        }
    }
}
