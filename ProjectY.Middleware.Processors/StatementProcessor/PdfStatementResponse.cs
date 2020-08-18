using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.StatementProcessor
{
    public class PdfStatementResponse : BaseResponse
    {
        public string Base64EncodedStatement { get; set; }
    }
}
