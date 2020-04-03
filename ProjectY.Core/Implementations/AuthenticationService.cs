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
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ICustomerDAO _customerDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly ISessionDAO _userSessionDAO;

        public AuthenticationService(ICustomerDAO customerDAO,
                                      ICryptoProvider cryptoProvider,
                                      IMessageProvider messageProvider,
                                      ISessionDAO userSessionDAO)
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

            //Delete current user session from database...
            await _userSessionDAO.DeleteByPhoneNumber(request.PhoneNumber);

            var CustomerSession = new Session
            {
                PhoneNumber = request.PhoneNumber,
                AuthToken = Guid.NewGuid().ToString(),
                DateCreated = DateTime.Now
            };

            var customerUpdate = new Customer
            {
                PhoneNumber = request.PhoneNumber,
                LastLogin = CustomerSession.DateCreated
            };

            //Create a new user session for login....
            await _userSessionDAO.Add(CustomerSession);

            //Update the last  login for the user to the present login time..
            await _customerDAO.UpdateLastLogin(customerUpdate);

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
