using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class MultipleTransferRequestDTO
    {
        public List<MultipleTransferDTO> Transfers { get; set; }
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
            if (Transfers == null)
            {
                problemSource = "Transfer List";
                return false;
            }
            foreach (var transfer in Transfers)
            {
                if (!transfer.IsValid(out source))
                {
                    problemSource = $"Transfer to {transfer.DestinationAccountId}: {source}";
                    return false;
                }
            }

            return true;
        }
    }
}
