
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class StatementRecordDTO
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public bool IsCredit { get; set; }
        public DateTime PostedDate { get; set; }
    }
}
