using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customers.SharedResources.DTOs;
using MediatR;

namespace Customers.BusinessLogicLayer.Queries
{
    public record GetAllCustomersQuery : IRequest<IEnumerable<CustomerDto>>;
}
