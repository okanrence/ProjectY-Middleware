using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeStatementProcessor : IStatementProcessor
    {


        public Task<PayloadResponse<IEnumerable<StatementRecordDTO>>> GetStatement(string accountNumber, DateTime start, DateTime end)
        {
            var response = new PayloadResponse<IEnumerable<StatementRecordDTO>>(true);
            var transactions = new List<StatementRecordDTO>() {
             new StatementRecordDTO
                {
                    Amount = 12000.5M,
                    Date = start,
                    Description = "Transfer to John Doe",
                    TranId = "M1240",
                    IsCredit = false,
                    PostedDate = start.ToString("dd-MMM-yyyy")
                },
                new StatementRecordDTO
                {
                    Amount = 1.34M,
                    Date = start,
                    Description = "Interest earned",
                     TranId = "  M1244",
                    IsCredit = true,
                    PostedDate = start.ToString("dd-MMM-yyyy")
                },
                new StatementRecordDTO
                {
                    Amount = 0.94M,
                    Date = start,
                    Description = "Account maintenance charges",
                     TranId = "M74",
                    IsCredit = false,
                    PostedDate = start.ToString("dd-MMM-yyyy")
                },
                new StatementRecordDTO
                {
                    Amount = 1.5M,
                    Date = start,
                    Description = "Airtime recharge",
                    TranId = "M12774",
                    IsCredit = false,
                    PostedDate = start.ToString("dd-MMM-yyyy")
                },
                new StatementRecordDTO
                {
                    Amount = 5M,
                    Date = start,
                    Description = "Bill payment- Shell Filling station",
                    TranId = "2478",
                    IsCredit = false,
                    PostedDate = start.ToString("dd-MMM-yyyy")
                }
            };

            response.SetPayload(transactions);
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<TransactionDetailsDTO>> GetTransactionDetails(string tranId, string tranDate, string accountNumber)
        {
            var response = new PayloadResponse<TransactionDetailsDTO>(true);

            var payload = new TransactionDetailsDTO()
            {
                Amount = 9000,
                DestinationAccountName = "Test Destination Account",
                DestinationAcountNumber = "2032211229",
                Narration = "Test Transaction",
                ReferenceNumber = "DIG/PY/989729711",
                //SourceAccountNumber = "312312313",
                TranDate = DateTime.Now.AddDays(-3),
                BankName = "GTB"
            };

            response.SetPayload(payload);
            return Task.FromResult(response);

        }

        public Task<BasicResponse> SendStatement(string accountNumber, string emailAddress, DateTime start, DateTime end)
        {
            return Task.FromResult(new BasicResponse(true));
        }

        public async Task<PayloadResponse<PdfStatementResponseDTO>> GetPdfStatement(string accountNumber, DateTime start, DateTime end)
        {
            var response = new PayloadResponse<PdfStatementResponseDTO>(true);
            var pdf = await File.ReadAllTextAsync($"{Directory.GetCurrentDirectory()}\\FakePdfStatement.txt");
            response.SetPayload(new PdfStatementResponseDTO
            {
                Base64Statement = pdf
            });

            return response;
        }
    }
}
