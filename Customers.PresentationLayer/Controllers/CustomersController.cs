using Customers.BusinessLogicLayer.Queries;
using Customers.SharedResources.Inputs;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Customers.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var query = new GetAllCustomersQuery();
            var customers = await _mediator.Send(query);

            if (customers == null || !customers.Any())
            {
                return NotFound("Nessun cliente trovato.");
            }

            return Ok(customers);
        }

        [HttpGet("searchCustomerByEmail")]
        public async Task<IActionResult> GetCustomerByEmail([FromQuery] string email)
        {
            /*
            var query = new GetCustomerIdByEmailQuery(email);
            var customer = await _mediator.Send(query);

            if (customer == null)
            {
                return NotFound("Cliente Non trovato.");
            }

            return Ok(customer)
            */;
            return null;
        }
    }
}
