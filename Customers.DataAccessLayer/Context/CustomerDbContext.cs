using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Customers.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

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
            // 1. Applica tutte le configurazioni Fluent API
            // Questo cerca ProductConfiguration.cs e CategoryConfiguration.cs
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Assicuriamo l'univocità dell'Email
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();

            // --- INIZIO SEEDING DATI (Inizializzazione Diretta) ---
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Mario",
                    LastName = "Rossi",
                    Email = "mario.rossi@acme.com",
                    DateOfBirth = new DateTime(1990, 5, 15),
                    CreatedDate = DateTime.UtcNow
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Giulia",
                    LastName = "Bianchi",
                    Email = "giulia.bianchi@acme.com",
                    DateOfBirth = new DateTime(1985, 8, 20),
                    CreatedDate = DateTime.UtcNow.AddDays(-1)
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Luca",
                    LastName = "Verdi",
                    Email = "luca.verdi@acme.com",
                    DateOfBirth = new DateTime(1998, 11, 30),
                    CreatedDate = DateTime.UtcNow.AddDays(-2)
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Sara",
                    LastName = "Neri",
                    Email = "sara.neri@acme.com",
                    DateOfBirth = new DateTime(2001, 3, 10),
                    CreatedDate = DateTime.UtcNow.AddDays(-3)
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Andrea",
                    LastName = "Gialli",
                    Email = "andrea.gialli@acme.com",
                    DateOfBirth = new DateTime(1975, 1, 1),
                    CreatedDate = DateTime.UtcNow.AddDays(-4)
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Elena",
                    LastName = "Bruno",
                    Email = "elena.bruno@acme.com",
                    DateOfBirth = new DateTime(1993, 7, 25),
                    CreatedDate = DateTime.UtcNow.AddDays(-5)
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Paolo",
                    LastName = "Rizzo",
                    Email = "paolo.rizzo@acme.com",
                    DateOfBirth = new DateTime(1980, 4, 12),
                    CreatedDate = DateTime.UtcNow.AddDays(-6)
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Chiara",
                    LastName = "Ferrari",
                    Email = "chiara.ferrari@acme.com",
                    DateOfBirth = new DateTime(2005, 9, 5),
                    CreatedDate = DateTime.UtcNow.AddDays(-7)
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Davide",
                    LastName = "Greco",
                    Email = "davide.greco@acme.com",
                    DateOfBirth = new DateTime(1988, 12, 18),
                    CreatedDate = DateTime.UtcNow.AddDays(-8)
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Laura",
                    LastName = "Sanna",
                    Email = "laura.sanna@acme.com",
                    DateOfBirth = new DateTime(1979, 6, 28),
                    CreatedDate = DateTime.UtcNow.AddDays(-9)
                }
            );
        }
    }
}
