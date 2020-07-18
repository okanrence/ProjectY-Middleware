using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class MultipleTransferRequestDTO
    {
        public List<MultipleTransferDTO> TransfersList { get; set; }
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
                problemSource = "All Pin characters must be numeric";
                return false;
            }
            if (TransfersList == null)
            {
                problemSource = "Transfer List";
                return false;
            }
            foreach (var transfer in TransfersList)
            {
                if (!transfer.IsValid(out source))
                {
                    problemSource = $"Transfer to account number {transfer.DestinationAccountId}: {source}";
                    return false;
                }
            }

            return true;
        }
    }
}
