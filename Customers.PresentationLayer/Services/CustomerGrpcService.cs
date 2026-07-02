using Azure;
using Customers.BusinessLogicLayer.Queries;
using Customers.PresentationLayer.Protos;
using Customers.SharedResources.DTOs;
using Grpc.Core;
using MediatR;

namespace Customers.PresentationLayer.Services
{
    public class CustomerGrpcService : CustomerGrpc.CustomerGrpcBase
    {
        private readonly IMediator _mediator;

        public CustomerGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<CustomerModel> TryToGetCustomerIdByEmail(CustomerIdSearchingByEmail request, ServerCallContext context)
        {
            var customerId = await _mediator.Send(new GetCustomerIdByEmailQuery(request.Email, request.BusinessName, request.VatNumber, request.CreatedAt != null ? request.CreatedAt.ToDateTime() : DateTime.MinValue));
            Console.WriteLine($"DEBUG: Risposta creata: {customerId}, {customerId}");
            CustomerModel responseDto = new CustomerModel{Id = customerId};
            return responseDto;
        }
    }
    
}
