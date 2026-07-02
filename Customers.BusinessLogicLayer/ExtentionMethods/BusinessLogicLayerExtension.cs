using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customers.BusinessLogicLayer.Mapper;
using Customers.BusinessLogicLayer.Queries;
using Customers.DataAccessLayer.Context;
using Customers.DataAccessLayer.Interfaces;
using Customers.DataAccessLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Customers.BusinessLogicLayer.ExtensionMethods
{
    public static class BusinessLogicLayerExtension
    {
        public static IServiceCollection AddBLLServices(this IServiceCollection services, string connectionString)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(GetAllCustomersQuery).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(GetCustomerIdByEmailQuery).Assembly);
            });
            services.AddDbContext<CustomerDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });
            services.AddScoped(typeof(ICustomerRepository), typeof(CustomerRepository));
            services.AddAutoMapper(typeof(AutoMapperProfile));

            return services;
        }
    }
}
