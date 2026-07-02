using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customers.SharedResources.DTOs
{
    public class CustomerDto
    {
        public string BusinessName { get; set; }
        public string Email { get; set; }
        public CustomerDto(string b, string e)
        {
            BusinessName = b;
            Email = e;
        }
    }
}
