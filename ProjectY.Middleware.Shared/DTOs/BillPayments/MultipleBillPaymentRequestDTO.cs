using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class MultipleBillPaymentRequestDTO
    {
        public List<MultipleBillPaymentDTO> Transactions { get; set; }
        public string Pin { get; set; }
        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;
            var source = string.Empty;

            if (string.IsNullOrEmpty(Pin))
            {
                problemSource = "Pin";
                return false;
            }
            if (Pin.Any(c => !char.IsDigit(c)))
            {
                problemSource = "Pin";
                return false;
            }
            if (Transactions == null)
            {
                problemSource = "Payment List";
                return false;
            }
            foreach (var transfer in Transactions)
            {
                if (!transfer.IsValid(out source))
                {
                    problemSource = $"Airtime purchase to {transfer.CustomerId}: {source}";
                    return false;
                }
            }

            return true;
        }
    }
}
