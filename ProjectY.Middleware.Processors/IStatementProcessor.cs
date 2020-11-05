using ProjectY.Middleware.Processors.StatementProcessor;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors
{
    public interface IStatementProcessor
    {
        Task<PayloadResponse<TransactionDetailsDTO>> GetTransactionDetails(string tranId, string tranDate, string accountNnumber);
        Task<PayloadResponse<PdfStatementResponseDTO>> GetPdfStatement(string accountNumber, DateTime start, DateTime end);
        Task<PayloadResponse<IEnumerable<StatementRecordDTO>>> GetStatement(string accountNumber, DateTime start, DateTime end);
        Task<BasicResponse> SendStatement(string accountNumber, string emailAddress, DateTime start, DateTime end);
    }
}

