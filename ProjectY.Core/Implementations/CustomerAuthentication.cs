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
    class CustomerAuthentication : ICustomerAuthentication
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
        public async Task<BasicResponse> Login(LoginRequestDTO request)
        {
            var response = new PayloadResponse<string>();

            var customer = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customer == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.INVALID_LOGIN_DETAILS,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            };

            var verifyPassword = await _cryptoProvider.AreEqual(request.Password, customer.Password, customer.PasswordSalt);
            if (!verifyPassword)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PASSWORD,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD)}");
            }

            //Verify if the user has a current session existin...
            var ongoingSession = await _userSessionDAO.FindByPhoneNumber(request.PhoneNumber);
            if (ongoingSession != null)
            {
                response.IsSuccessful = true;
                response.SetPayload(ongoingSession.SessionToken);
                return response;
            }

            var CustomerSession = new Session
            {
                PhoneNumber = request.PhoneNumber,
                SessionToken = Guid.NewGuid().ToString(),
                DateCreated = DateTime.Now
            };

            await _userSessionDAO.Add(CustomerSession);
            response.IsSuccessful = true;
            response.SetPayload(CustomerSession.SessionToken);

            return response;
        }

        public async Task<BasicResponse> Logout(LogoutRequestDTO request)
        {
            var response = new BasicResponse();
            //Verify if the user has a current session existin...
            var ongoingSession = await _userSessionDAO.FindByPhoneNumber(request.PhoneNumber);
            if (ongoingSession != null)
            {
                await _userSessionDAO.Delete(request);
                response.IsSuccessful = true;
                return response;
            }
            return response;
        }
    }
}
