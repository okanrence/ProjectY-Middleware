using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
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
        private readonly ISessionDAO _sessionDAO;
        private readonly SystemSettings _settings;

        public AuthenticationService(ICustomerDAO customerDAO,
                                      ICryptoProvider cryptoProvider,
                                      IMessageProvider messageProvider,
                                      ISessionDAO sessionDAO, IOptions<SystemSettings> settingsProvider)
        {
            _customerDAO = customerDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _sessionDAO = sessionDAO;
            _settings = settingsProvider.Value;
        }
        public async Task<PayloadResponse<LoginResponseDTO>> Login(LoginRequestDTO request)
        {
            var response = new PayloadResponse<LoginResponseDTO>();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var customer = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customer == null)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.INVALID_LOGIN_DETAILS,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            };

            if (customer.ProfileStatus == ProfileStatus.Locked.ToString() || 
                customer.ProfileStatus == ProfileStatus.Disabled.ToString())
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.ACCOUNT_LOCKED_DISABLED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_LOCKED_DISABLED));
            }

            var verifyPassword = await _cryptoProvider.AreEqual(request.Password, customer.Password, customer.PasswordSalt);
            if (!verifyPassword)
            {
                if (customer.FailedLoginCounts < _settings.MaximumLoginAttempt)
                {
                    customer.FailedLoginCounts += 1;
                    await _customerDAO.Update(customer);
                }

                if (customer.FailedLoginCounts == _settings.MaximumLoginAttempt)
                {
                    customer.ProfileStatus = ProfileStatus.Locked.ToString();
                    await _customerDAO.Update(customer);
                }

                    return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_LOGIN_DETAILS,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            }

            if (customer.FailedLoginCounts == _settings.MaximumLoginAttempt)
            {
                customer.ProfileStatus = ProfileStatus.Locked.ToString();
                await _customerDAO.Update(customer);
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.ACCOUNT_LOCKED_DISABLED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_LOCKED_DISABLED));
            }

            //Delete current user session from database...
            await _sessionDAO.DeleteByPhoneNumber(request.PhoneNumber);

            var CustomerSession = new Session
            {
                PhoneNumber = request.PhoneNumber,
                AuthToken = Guid.NewGuid().ToString(),
                DateCreated = DateTime.Now
            };

            customer.LastLogin = CustomerSession.DateCreated;

            var ticket = _sessionDAO.Begin();
            _customerDAO.Join(ticket);

            //Create a new user session for login....
            await _sessionDAO.Add(CustomerSession);

            //Update the last  login for the user to the present login time..
            await _customerDAO.Update(customer);

            ticket.Commit();

            response.IsSuccessful = true;
            var loginResponseDTO = new LoginResponseDTO()
            {
                AuthToken = CustomerSession.AuthToken
            };
            response.SetPayload(loginResponseDTO);

            return response;
        }

        public async Task Logout(string AuthToken)
        {
            await _sessionDAO.Delete(AuthToken);
        }

        public async Task<PayloadResponse<AuthenticatedUserDTO>> ValidateSession(string AuthToken)
        {
            var response = new PayloadResponse<AuthenticatedUserDTO>();
            var session = await _sessionDAO.FindByAuthToken(AuthToken);
            if (session == null)
            {
                return ErrorResponse.Create<PayloadResponse<AuthenticatedUserDTO>>(
                         FaultMode.CLIENT_INVALID_ARGUMENT,
                         ResponseCodes.INVALID_SESSION_TOKEN,
                         $"{_messageProvider.GetMessage(ResponseCodes.INVALID_SESSION_TOKEN)}");
            };

            response.IsSuccessful = true;

            response.SetPayload(new AuthenticatedUserDTO() { PhoneNumber = session.PhoneNumber });
            return response;
        }
    }
}
