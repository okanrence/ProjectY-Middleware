using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{

    public class CustomerValidationDTO
    {
        public string ProductCode { get; set; }
        public string CustomerId { get; set; }
        public string FullName { get; set; }
        public int Amount { get; set; }
        public bool IsAmountFixed { get; set; }
        public int AmountType { get; set; }
        public string AmountTypeDescription { get; set; }
        public string CustomerName { get; set; }
        public int? BasketId { get; set; }
        public string Address { get; set; }

    }
}
