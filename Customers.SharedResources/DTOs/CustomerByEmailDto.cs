using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customers.SharedResources.DTOs
{
    public class CustomerByEmailDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public CustomerByEmailDto(string f, string l)
        {
            FirstName = f;
            LastName = l;
        }
    }
}
