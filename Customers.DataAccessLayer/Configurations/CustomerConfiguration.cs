using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customers.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Customers.DataAccessLayer.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            var customers = new List<Customer>();
            string[] types = { "S.r.l.", "S.p.A.", "S.n.c.", "Group" };

            for (int i = 1; i <= 20; i++)
            {
                customers.Add(new Customer
                {
                    Id = i.ToString(), // Fondamentale specificare l'ID per il Seeding
                    BusinessName = $"Azienda Cliente {i} {types[i % types.Length]}",
                    VatNumber = $"IT{(10000000000 + i)}", // Genera P.IVA fittizia di 11 cifre
                    Email = $"contact@azienda{i}.it",
                    CreatedAt = new DateTime(2024, 1, 1).AddDays(i)
                });
            }

            builder.HasData(customers);
        }
    }
}
