using System;

namespace POSCartApp.Models
{
    public class PaymentResultViewModel
    {
        public Order Order { get; set; }
        public string PaymentMode { get; set; }
    }
}
