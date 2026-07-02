using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customers.DataAccessLayer.Entities
{
    public class Customer
    {
        public string Id { get; set; }
        public string BusinessName { get; set; } = string.Empty; // Ragione Sociale
        public string VatNumber { get; set; } = string.Empty;    // Partita IVA
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
