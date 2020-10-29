using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CardRequestDTO
    {
        public string AccountNumber { get; set; }
        public string BranchCode { get; set; }
        public CardType CardType { get; set; }

    }

}
