using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Customer
    {
        public int CustomerId { get; set; }  // customer_id
        public string Name { get; set; }     // name
        public string Address { get; set; }  // address
        public string Phone { get; set; }    // phone
        public bool Active { get; set; }     // active
    }
}
