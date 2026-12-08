using System;
using System.Collections.Generic;
using System.Text;

namespace Sales_Database.modals
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }
        public decimal Sales {  get; set; }
    }
}
