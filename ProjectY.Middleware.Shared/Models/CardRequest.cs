using ProjectY.Middleware.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class CardRequest : BaseModel
    {
        public string AccountNumber { get; set; }
        public CardType CardType { get; set; }
        public string ConfirmationNumber { get; set; }
        public string BranchCode { get; set; }
        public string ErrorMessage { get; set; }
        public CardStatus RequestStatus { get; set; }
        public long UserId { get; set; }
    }


  
}
