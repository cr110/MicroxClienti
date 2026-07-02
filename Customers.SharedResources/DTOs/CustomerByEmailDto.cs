using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customers.SharedResources.DTOs
{
    public class CustomerIdByEmailDto
    {
        public string Id { get; set; }
        public CustomerIdByEmailDto(string id)
        {
            Id = id;
        }
    }
}
