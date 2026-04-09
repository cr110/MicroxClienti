using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Customers.BusinessLogicLayer.Queries;
using Customers.DataAccessLayer.Interfaces;
using Customers.SharedResources.DTOs;
using MediatR;

namespace Customers.BusinessLogicLayer.Handlers
{
    public class GetCustomerByEmailHandler : IRequestHandler<GetCustomerByEmailQuery, CustomerByEmailDto>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public GetCustomerByEmailHandler(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<CustomerByEmailDto> Handle(GetCustomerByEmailQuery request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetCustomerByEmailAsync(request.email);
            return new CustomerByEmailDto(customer.FirstName, customer.LastName);
        }
    }
}
