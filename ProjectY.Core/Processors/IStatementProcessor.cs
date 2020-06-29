using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Processors
{
    public interface IStatementProcessor
    {
        Task<PayloadResponse<IEnumerable<StatementRecordDTO>>> GetStatement(string accountNumber, DateTime start, DateTime end);
        Task<BasicResponse> SendStatement(string accountNumber, string emailAddress, DateTime start, DateTime end);
    }
}

