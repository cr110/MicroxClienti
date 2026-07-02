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
    public class GetCustomerIdByEmailHandler : IRequestHandler<GetCustomerIdByEmailQuery, string>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public GetCustomerIdByEmailHandler(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }
        
        public async Task<string> Handle(GetCustomerIdByEmailQuery request, CancellationToken cancellationToken)
        {
            var customerId = await _customerRepository.TryToGetCustomerIdByEmailAsync(request.email);

            if (string.IsNullOrEmpty(customerId))
            {
                var newCustomer = new Customer
                {
                    Email = request.email,
                    BusinessName = request.businessName, // Dati necessari solo se crei
                    VatNumber = request.vatNumber,
                    CreatedAt = request.createdAt
                };
                customerId = await _customerRepository.AddCustomerAsync(newCustomer);
            }
            return customerId;

        }
    }
}
