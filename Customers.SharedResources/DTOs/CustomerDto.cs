using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customers.SharedResources.DTOs
{
    public class CustomerDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public CustomerDto(string f, string l, string e)
        {
            FirstName = f;
            LastName = l;
            Email = e;
        }
    }
}
