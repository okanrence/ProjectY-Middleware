using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class MultipleTransferDTO : TransferRequestDTO
    {
        public MultipleTransferDTO()
        {
            SaveBeneficiary = false;
        }

        public bool SaveBeneficiary { get; set; }

    }
}
