using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Utilities;

namespace ProjectY.Middleware.Core.Implementations
{
    public class CustomerAuthentication : ICustomerAuthentication
    {
        private readonly ICustomerDAO _customerDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IUserSessionDAO _userSessionDAO;

        public CustomerAuthentication(ICustomerDAO customerDAO,
                                      ICryptoProvider cryptoProvider,
                                      IMessageProvider messageProvider,
                                      IUserSessionDAO userSessionDAO)
        {
            _customerDAO = customerDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _userSessionDAO = userSessionDAO;
        }
        public async Task<PayloadResponse<string>> Login(LoginRequestDTO request)
        {
            var response = new PayloadResponse<string>();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<string>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var customer = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customer == null)
            {
                return ErrorResponse.Create<PayloadResponse<string>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.INVALID_LOGIN_DETAILS,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            };

            var verifyPassword = await _cryptoProvider.AreEqual(request.Password, customer.Password, customer.PasswordSalt);
            if (!verifyPassword)
            {
                return ErrorResponse.Create<PayloadResponse<string>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_LOGIN_DETAILS,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            }

            //Verify if the user has a current session existin...
            var ongoingSession = await _userSessionDAO.FindByPhoneNumber(request.PhoneNumber);
            if (ongoingSession != null)
            {
                await _userSessionDAO.Delete(ongoingSession.AuthToken);
            }

            var CustomerSession = new Session
            {
                PhoneNumber = request.PhoneNumber,
                AuthToken = Guid.NewGuid().ToString(),
                DateCreated = DateTime.Now
            };

            await _userSessionDAO.Add(CustomerSession);
            response.IsSuccessful = true;
            response.SetPayload(CustomerSession.AuthToken);

            return response;
        }

        public async Task Logout(string AuthToken)
        {
            await _userSessionDAO.Delete(AuthToken);
        }

        public async Task<PayloadResponse<Session>> ValidateSession(string AuthToken)
        {
            var response = new PayloadResponse<Session>();
            var session = await _userSessionDAO.FindByAuthToken(AuthToken);
            if (session == null)
            {
                return ErrorResponse.Create<PayloadResponse<Session>>(
                         FaultMode.CLIENT_INVALID_ARGUMENT,
                         ResponseCodes.INVALID_SESSION_TOKEN,
                         $"{_messageProvider.GetMessage(ResponseCodes.INVALID_SESSION_TOKEN)}");
            };

            response.IsSuccessful = true;
            response.SetPayload(session);
            return response;
        }
    }
}
