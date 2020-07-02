using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(IUserDAO userDAO,
                                      ICryptoProvider cryptoProvider, ILogger<AuthenticationService> logger,
                                      IMessageProvider messageProvider, IDeviceDAO deviceDAO,
                                      ISessionDAO sessionDAO, IOptions<SystemSettings> settingsProvider)
        {
            _customerDAO = userDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _deviceDAO = deviceDAO;
            _sessionDAO = sessionDAO;
            _settings = settingsProvider.Value;
            _logger = logger;
        }
        public async Task<PayloadResponse<LoginResponseDTO>> LoginAsync(LoginRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");
            var response = new PayloadResponse<LoginResponseDTO>();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _customerDAO.FindByUsername(request.Username);
            if (user == null)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.INVALID_LOGIN_DETAILS,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            };

            if (user.ProfileStatus == ProfileStatus.Locked)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.ACCOUNT_LOCKED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_LOCKED));
            }

            if (user.ProfileStatus == ProfileStatus.Disabled)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.ACCOUNT_DISABLED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_DISABLED));
            }

            var verifyPassword = await _cryptoProvider.AreEqualAsync(request.Password, user.Password, user.PasswordSalt);
            if (!verifyPassword)
            {
                user.FailedLoginCount += 1;

                if (user.FailedLoginCount >= _settings.MaximumLoginAttempt)
                {
                    user.ProfileStatus = ProfileStatus.Locked;
                }

                await _customerDAO.Update(user);

                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                    FaultMode.CLIENT_INVALID_ARGUMENT,
                    ResponseCodes.INVALID_LOGIN_DETAILS,
                    $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            }

            //Commented on request of the tester.
            //var device = await _deviceDAO.Find(request.DeviceId);
            //if (device != null)
            //{
            //    if (device.User == null)
            //    {
            //        return await AddDeviceIfAllowed(user.Id);
            //    }
            //    if (device.UserId != user.Id)
            //    {
            //        return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(FaultMode.UNAUTHORIZED,
            //           ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            //    }
            //    if (!device.IsActive)
            //    {
            //        return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(FaultMode.UNAUTHORIZED,
            //            ResponseCodes.DEVICE_DISABLED, _messageProvider.GetMessage(ResponseCodes.DEVICE_DISABLED));
            //    }
            //}
            //else
            //{
            //    return await AddDeviceIfAllowed(user.Id);
            //}


            //Delete current user session from database...
            await _sessionDAO.DeleteByUserId(user.Id);

            var CustomerSession = new Session
            {
                UserId = user.Id,
                AuthToken = Guid.NewGuid().ToString(),
                DeviceId = request.DeviceId,
                DateCreated = DateTime.Now
            };
            var lastLoginDate = user.LastLogin;
            user.LastLogin = CustomerSession.DateCreated;

            var ticket = _sessionDAO.Begin();
            _customerDAO.Join(ticket);

            //Create a new user session for login....
            await _sessionDAO.Add(CustomerSession);

            //Update the last  login for the user to the present login time..
            await _customerDAO.Update(user);

            ticket.Commit();

            var loginResponseDTO = new LoginResponseDTO
            {
                AuthToken = CustomerSession.AuthToken,
                OnboardingStatus = user.OnboardingStatus,
                UserDetails = new UserDTO
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Gender = user.Gender,
                    LastLogin = lastLoginDate,
                    Bvn = user.Bvn
                }
            };
            response.IsSuccessful = true;

            response.SetPayload(loginResponseDTO);

            return response;
        }

        private async Task<PayloadResponse<LoginResponseDTO>> AddDeviceIfAllowed(long userId)
        {
            var deviceCount = await _deviceDAO.CountAssignedDevices(userId);
            if (deviceCount < _settings.DeviceCount)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(FaultMode.UNAUTHORIZED,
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

        public async Task<PayloadResponse<AuthenticatedUserDTO>> ValidateSessionAsync(string AuthToken)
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

            response.SetPayload(new AuthenticatedUserDTO() { UserId = session.UserId, DeviceId = session.DeviceId });
            return response;
        }
    }
}
