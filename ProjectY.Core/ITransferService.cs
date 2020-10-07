using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ITransferService
    {
        Task<PayloadResponse<IEnumerable<OtherBankDTO>>> GetBanksAsync();
        Task<PayloadResponse<TransferResponseDTO>> TransferAsync(AuthenticatedTransfer request, long userId);
        Task<PayloadResponse<TransferResponseDTO>> SelfTransferAsync(SelfTransferDTO request, long userId);
        Task<PayloadResponse<MultipleTransferResponseDTO>> MultipleTransferAsync(MultipleTransferRequestDTO request, long userId);
        Task<PayloadResponse<NameEnquiryResponseDTO>> GetAccountNameAsync(string accountNumber, string bankCode);
        Task<PayloadResponse<TransferResponseDTO>> BeneficiaryTransferAsync(BeneficiaryTransferRequestDTO request, long userId);
        Task<PayloadResponse<TransferResponseDTO>> ScheduledTransferAsync(ScheduledPaymentRequestDTO request, long userId);
        Task<PayloadResponse<IEnumerable<ScheduledPaymentsDTO>>> GetScheduledPaymentsAsync(long userId, ScheduleType? scheduleType = null);
        Task<BasicResponse> StopSchedule(string reference, long userId);
        Task<PayloadResponse<TransferChargesResponse>> GetApplicableChargeAsync(double amount);
        Task<PayloadResponse<IEnumerable<OtherBankDTO>>> Decode(string accountNumber);
    }
}
