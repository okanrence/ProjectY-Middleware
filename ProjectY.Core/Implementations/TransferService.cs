using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class TransferService : ITransferService
    {
        private readonly IMessageProvider _messageProvider;
        private readonly IBankServiceProvider _bankServiceProvider;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IUserDAO _userDAO;
        private readonly IFundsTransferDAO _fundsTransferDAO;
        public TransferService(IMessageProvider messageProvider, IBankServiceProvider bankServiceProvider,
                               ICryptoProvider cryptoProvider, IUserDAO userDAO, IFundsTransferDAO fundsTransferDAO)
        {
            _messageProvider = messageProvider;
            _bankServiceProvider = bankServiceProvider;
            _cryptoProvider = cryptoProvider;
            _userDAO = userDAO;
            _fundsTransferDAO = fundsTransferDAO;
        }

        public async Task<BasicResponse> IntraBankTransfer(IntraBankTransferRequestDTO request, long userId)
        {
            var response = new BasicResponse(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.FindById(userId);

            var verifyPin = await _cryptoProvider.AreEqual(request.Pin, user.Pin, user.PinSalt);
            if (verifyPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }

            var fundsTransfer = new FundsTransfer
            {
                UserId = userId,
                SourceAccountNumber = request.SourceAccountNumber,
                DestinationAccountNumber = request.DestinationAccountNumber,
                Amount = request.Amount,
                Narration = request.Narration,
                ClientReference = request.ClientReference,
                TransferStatus = TransferStatus.Started,
                TransferType = TransferType.IntraBankTransfer,
                DateCreated = DateTime.Now
            };

            var tranferRequest = new TransferRequestDTO
            {
                Amount = request.Amount,
                SourceAccountId = request.SourceAccountNumber,
                DestinationAccountId = request.DestinationAccountNumber,
                Narration = request.Narration
            };

            var transferCreated = await _fundsTransferDAO.Add(fundsTransfer);
            var transferResponse = await _bankServiceProvider.Transfer(tranferRequest, request.ClientReference);
            
            if (!transferResponse.IsSuccessful)
            {
                fundsTransfer.Id = transferCreated;
                fundsTransfer.TransferStatus = TransferStatus.Failed;
                await _fundsTransferDAO.Update(fundsTransfer);
                return transferResponse;
            }

            fundsTransfer.Id = transferCreated;
            fundsTransfer.TransferStatus = TransferStatus.Successful;
            await _fundsTransferDAO.Update(fundsTransfer);

            response.IsSuccessful = true;
            return response;
        }
    }
}
