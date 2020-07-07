using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.BillPayments
{

    [Serializable()]
   public class BaseRequest
    {
        public string TerminalId { get; } = "4PRY0001";
    }
}
