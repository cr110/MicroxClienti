using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customers.SharedResources.DTOs;
using Customers.SharedResources.Inputs;
using MediatR;

namespace Customers.BusinessLogicLayer.Queries
{
    public record GetCustomerIdByEmailQuery(string email, string businessName, string vatNumber, DateTime createdAt) : IRequest<string>;
}
