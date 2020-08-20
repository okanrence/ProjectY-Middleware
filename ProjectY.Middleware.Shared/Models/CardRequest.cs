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
        public Status RequestStatus { get; set; }
        public long UserId { get; set; }
    }

    public enum CardType
    {
        Verve = 1,
        MasterCardDebit
    }

    public enum Status
    {
        RequestLoggedSuccesfully = 1,
        Pending,
        RequestFailed
    }
}
