using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Customers.BusinessLogicLayer.Queries;
using Customers.DataAccessLayer.Entities;
using Customers.DataAccessLayer.Interfaces;
using Customers.SharedResources.DTOs;
using MediatR;

namespace Customers.BusinessLogicLayer.Handlers
{
    public class GetAllCustomersHandler : IRequestHandler<GetAllCustomersQuery, IEnumerable<CustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public GetAllCustomersHandler(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {  
            var customers = (await _customerRepository.GetAllCustomersAsync()).Select(c => new CustomerDto
            (
                c.FirstName,
                c.LastName,
                c.Email
            ));
            return customers;
        }
    }
}
