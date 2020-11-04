using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Core.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserDAO _userDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly IDeviceDAO _deviceDAO;
        private readonly IAccountService _accountService;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly ISessionDAO _sessionDAO;
        private readonly SystemSettings _settings;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;
        private readonly ICacheProvider _cacheProvider;

        public AuthenticationService(IUserDAO userDAO,
                                      ICryptoProvider cryptoProvider, ILogger<AuthenticationService> logger, ICacheOptionsProvider cacheOptionsProvider, ICacheProvider cacheProvider,
                                      IMessageProvider messageProvider, IDeviceDAO deviceDAO, IAccountService accountService,
                                      ISessionDAO sessionDAO, IOptions<SystemSettings> settingsProvider)
        {
            _userDAO = userDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _deviceDAO = deviceDAO;
            _accountService = accountService;
            _sessionDAO = sessionDAO;
            _settings = settingsProvider.Value;
            _logger = logger;
            _cacheOptionsProvider = cacheOptionsProvider;
            _cacheProvider = cacheProvider;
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

            var user = await _userDAO.FindByUsername(request.Username);
            if (user == null)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.INVALID_LOGIN_DETAILS,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            };

            if (user.IsLocked)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.ACCOUNT_LOCKED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_LOCKED));
            }

       //     GetUserAccountsAsync(user.Id);


            var verifyPassword = await _cryptoProvider.AreEqualAsync(request.Password, user.Password, user.PasswordSalt);
            if (!verifyPassword)
            {
                user.FailedLoginCount++;

                await _userDAO.Update(user);

                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                    FaultMode.CLIENT_INVALID_ARGUMENT,
                    ResponseCodes.INVALID_LOGIN_DETAILS,
                    $"{_messageProvider.GetMessage(ResponseCodes.INVALID_LOGIN_DETAILS)}");
            }

            if (user.ProfileStatus == ProfileStatus.Disabled)
            {
                return ErrorResponse.Create<PayloadResponse<LoginResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.ACCOUNT_DISABLED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_DISABLED));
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
                DeviceId = request.DeviceId
            };
            var lastLoginDate = user.LastLogin;
            user.LastLogin = CustomerSession.DateCreated;
            user.FailedLoginCount = 0;
            var ticket = _sessionDAO.Begin();
            _userDAO.Join(ticket);

            //Create a new user session for login....
            await _sessionDAO.Add(CustomerSession);

            //Update the last  login for the user to the present login time..
            await _userDAO.Update(user);

            ticket.Commit();

            //Pre-fetch some resources user might need here and store in cache
            //eg  beneficiaries, statement, **list of accounts**, list of cards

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

        public async void GetUserAccountsAsync(long userId)
        {
            var cacheOptions = _cacheOptionsProvider.GetOptions(Shared.DistributedCache.CacheEnum.PrefetchedAccounts);
            var cacheKey = $"{cacheOptions.Identifier}-{userId}";
            var cachedAccounts = await _cacheProvider.Get<IEnumerable<BankAccountDTO>>(cacheKey);

            if (cachedAccounts != null)
            {
                var accounts = await _accountService.GetUserAccountsAsync(userId);
                if (accounts.IsSuccessful) await _cacheProvider.Set(cacheKey, accounts.GetPayload().ToList(), cacheOptions);
            }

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

        public async Task Logout(long userId)
        {
            await _sessionDAO.DeleteByUserId(userId);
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
