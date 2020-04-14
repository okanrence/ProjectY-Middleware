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
        private readonly IUserDAO _customerDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly IDeviceDAO _deviceDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly ISessionDAO _sessionDAO;
        private readonly SystemSettings _settings;
        private const int DEVICE_COUNT = 2;//TODO: Move to external source

        public AuthenticationService(IUserDAO customerDAO,
                                      ICryptoProvider cryptoProvider,
                                      IMessageProvider messageProvider, IDeviceDAO deviceDAO,
                                      ISessionDAO sessionDAO, IOptions<SystemSettings> settingsProvider)
        {
            _customerDAO = customerDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _deviceDAO = deviceDAO;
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

            if (customer.ProfileStatus == ProfileStatus.Locked)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.ACCOUNT_LOCKED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_LOCKED));
            }

            if (customer.ProfileStatus == ProfileStatus.Disabled)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.ACCOUNT_DISABLED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_DISABLED));
            }

            var verifyPassword = await _cryptoProvider.AreEqual(request.Password, customer.Password, customer.PasswordSalt);
            if (!verifyPassword)
            {
                customer.FailedLoginCount += 1;

                if (customer.FailedLoginCount >= _settings.MaximumLoginAttempt)
                {
                    customer.ProfileStatus = ProfileStatus.Locked;
                }

                await _customerDAO.Update(customer);
                
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                    FaultMode.CLIENT_INVALID_ARGUMENT,
                    ResponseCodes.INVALID_LOGIN_DETAILS,
                    $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            }

            var device = await _deviceDAO.Find(request.DeviceId);
            if (device != null)
            {
                if (device.User == null)
                {
                    return await AddDeviceIfAllowed(customer.Id);
                }
                if (device.UserId != customer.Id)
                {
                    return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(FaultMode.UNAUTHORIZED,
                       ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
                }
                if (!device.IsActive)
                {
                    return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(FaultMode.UNAUTHORIZED,
                        ResponseCodes.DEVICE_DISABLED, _messageProvider.GetMessage(ResponseCodes.DEVICE_DISABLED));
                }
            }
            else
            {
                return await AddDeviceIfAllowed(customer.Id);
            }


            //Delete current user session from database...
            await _sessionDAO.DeleteByUserId(customer.Id);

            var CustomerSession = new Session
            {
                UserId = customer.Id,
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

        private async Task<PayloadResponse<LoginResponseDTO>> AddDeviceIfAllowed(long userId)
        {
            var deviceCount = await _deviceDAO.CountAssignedDevices(userId);
            if (deviceCount < DEVICE_COUNT)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
                    ResponseCodes.NEW_DEVICE_DETECTED, _messageProvider.GetMessage(ResponseCodes.NEW_DEVICE_DETECTED));
            }
            else
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(FaultMode.LIMIT_EXCEEDED,
                    ResponseCodes.DEVICE_LIMIT_REACHED, _messageProvider.GetMessage(ResponseCodes.DEVICE_LIMIT_REACHED));
            }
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

            response.SetPayload(new AuthenticatedUserDTO() { UserId = session.UserId });
            return response;
        }
    }
}
