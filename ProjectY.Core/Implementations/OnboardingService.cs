using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Shared.Enums;

namespace ProjectY.Middleware.Core.Implementations
{
    public class OnboardingService : IOnboardingService
    {
        private readonly IBvnProcessor _bvnServiceProvider;
        private readonly ILogger<OnboardingService> _logger;
        private readonly INotificationService _notificationService;
        private readonly IUserDAO _userDAO;
        private readonly IOtpService _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IDeviceDAO _deviceDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly IAccountOpeningProcessor _accountOpeningProvider;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IBankingServicesProcessor _bankServiceProccessor;
        private readonly ICacheProvider _cacheProvider;
        private readonly IPostBridgeProcessor _postBridgeProvider;
        private readonly IDocumentDAO _documentDAO;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;
        private readonly SystemSettings _settings;
        private readonly IDocumentManager _documentManager;

        public OnboardingService(
            IBvnProcessor bvnServiceProvider, ILogger<OnboardingService> logger, INotificationService notificationService,
            IOtpService otpService, ISecretQuestionDAO secretQuestionDAO, IDeviceDAO deviceDAO, IDocumentManager documentManager, IDocumentDAO documentDAO, IOptions<SystemSettings> settings, ICacheOptionsProvider cacheOptionsProvider,
            IMessageProvider messageProvider, IUserDAO userDAO, IValidators validators, IAccountOpeningProcessor accountOpeningProvider,
            ICryptoProvider cryptoProvider, IPostBridgeProcessor postBridgeProvider, IBankingServicesProcessor bankServiceProvider, ICacheProvider cacheProvider)
        {
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
            _deviceDAO = deviceDAO;
            _messageProvider = messageProvider;
            _logger = logger;
            _notificationService = notificationService;
            _bvnServiceProvider = bvnServiceProvider;
            _userDAO = userDAO;
            _validators = validators;
            _accountOpeningProvider = accountOpeningProvider;
            _cryptoProvider = cryptoProvider;
            _postBridgeProvider = postBridgeProvider;
            _bankServiceProccessor = bankServiceProvider;
            _cacheProvider = cacheProvider;
            _documentDAO = documentDAO;
            _cacheOptionsProvider = cacheOptionsProvider;
            _settings = settings.Value;
            _documentManager = documentManager;
        }


        public async Task<BasicResponse> CompleteOnboardingAsync(CompleteOnboardingDTO request)
        {
            //_logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse();


            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.FindByUsername(request.Username);
            if (user == null)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.USER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            };

            var reference = Guid.NewGuid().ToString();
            var fileName = $"{reference}.{request.Signature.Extension}";
            var filePath = $"{_settings.SignatureDirectory}{Path.DirectorySeparatorChar}{user.Id}";
            var docType = DocumentType.SIGNATURE;


            var ticket = _userDAO.Begin();
            _deviceDAO.Join(ticket);
            _documentDAO.Join(ticket);

            try
            {
                var bankDetails = await GetCustomerAsync(user.AccountNumber);

                if (!bankDetails.IsSuccessful)
                {
                    return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                      ResponseCodes.ACCOUNT_NOT_FOUND, _messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_FOUND));
                }

                if (string.IsNullOrEmpty(user.Bvn))
                {
                    var bvnResponse = await _bankServiceProccessor.GetBvn(user.AccountNumber);
                    if (bvnResponse.IsSuccessful)
                    {
                        user.Bvn = bvnResponse.GetPayload();
                    }

                }

                user.Cif = bankDetails.GetPayload().CustomerId;

                var file = await _documentManager.SaveDocumentAsync(filePath, fileName, request.Signature.RawData);

                var signatureDocument = new Document
                {
                    Path = file,
                    Reference = reference,
                    UserId = user.Id,
                    Type = docType,
                };

                user.ProfileStatus = ProfileStatus.Active;
                user.OnboardingStatus = OnboardingStatus.Completed;

                //Intentional
                //var device = new Device
                //{
                //    DeviceId = request.DeviceId,
                //    UserId = user.Id,
                //    Model = request.DeviceModel
                //};
                // await _deviceDAO.Add(device);

                await _documentDAO.Add(signatureDocument);
                await _userDAO.Update(user);
                ticket.Commit();
                response.IsSuccessful = true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error completing onboarding for {0}", new[] { request.Username });
                _ = _documentManager.RemoveDocumentAsync($"{filePath}{Path.DirectorySeparatorChar}{fileName}");
                ticket.Rollback();

                return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                        ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }

            return response;
        }

        public async Task<PayloadResponse<InitiateOnboardingResponseDTO>> InitiateOnboardingAsync(InitiateOnboardingRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<InitiateOnboardingResponseDTO>(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };


            if (!request.IsExistingCustomer && await _userDAO.BvnIsRegistered(request.Bvn))
            {
                return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BVN_ALREADY_REGISTERED, $"{_messageProvider.GetMessage(ResponseCodes.BVN_ALREADY_REGISTERED)}");
            }
            var customerDetailsResponse = await GetCustomerAsync(request.AccountNumber);

            if (!customerDetailsResponse.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.ACCOUNT_NOT_FOUND, $"{_messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_FOUND)}");
            }
            var customerDetails = customerDetailsResponse.GetPayload();

            if ((await _userDAO.FindByCustomerId(customerDetails.CustomerId)) != null)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.USER_ALREADY_EXIST, $"{_messageProvider.GetMessage(ResponseCodes.USER_ALREADY_EXIST)}");
            }

            //if (!(await _deviceDAO.IsAvailable(request.DeviceId)))
            //{
            //    return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE,
            //        ResponseCodes.DEVICE_NOT_AVAILABLE, _messageProvider.GetMessage(ResponseCodes.DEVICE_NOT_AVAILABLE));
            //}

            if (!await _userDAO.UsernameIsAvailable(request.Username))
            {
                return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.USERNAME_ALREADY_TAKEN,
                        $"{_messageProvider.GetMessage(ResponseCodes.USERNAME_ALREADY_TAKEN)}");
            };

            var IsValidPassword = await _validators.IsValidPaswordAsync(request.NewPassword.Password);
            if (!IsValidPassword)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_PASSWORD_FORMAT,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT));
            }
            string accountNumber = string.Empty;
            if (!request.IsExistingCustomer)
            {
                var accountOpeningResponse = await _accountOpeningProvider.CreateAccountAsync(request.Bvn, request.PhoneNumber,
                    DateTime.Parse(request.DateOfBirth).ToString("MM/dd/yyyy"));

                if (!accountOpeningResponse.IsSuccessful) return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, accountOpeningResponse.Error.ErrorCode,
                      accountOpeningResponse.Error.Description);

                accountNumber = accountOpeningResponse.GetPayload().AccountNumber;
                await CreateUserAsync(request, accountNumber);
            }
            else
            {
                await CreateUserAsync(request);
            }

            var payload = new InitiateOnboardingResponseDTO() { AccountNumber = accountNumber, IsNewCustomer = !request.IsExistingCustomer };
            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<BvnDetailsDTO>> ValidateBvnAsync(string bvn, string dateOfBirth)
        {

            _logger.LogInformation($"{nameof(bvn)} => {bvn}; {nameof(dateOfBirth)} => {dateOfBirth}");

            var response = new PayloadResponse<BvnDetailsDTO>(false);

            var isValidDob = DateTime.TryParse(dateOfBirth, out var dtDob);
            if (string.IsNullOrEmpty(bvn) || !isValidDob)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_INPUT_PARAMETER, _messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER));
            }

            var bvnIsRegistered = await _userDAO.BvnIsRegistered(bvn);
            if (bvnIsRegistered)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.BVN_ALREADY_REGISTERED, _messageProvider.GetMessage(ResponseCodes.BVN_ALREADY_REGISTERED));
            }

            var result = await GetBvnAsync(bvn);

            if (!result.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }

            var payload = result.GetPayload();
            DateTime bvnDob = Convert.ToDateTime(payload.DateOfBirth);
            if (!dtDob.Equals(bvnDob))
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }

            if (string.IsNullOrEmpty(payload.PhoneNumber))
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.NO_PHONE_NUMBER_FOUND, _messageProvider.GetMessage(ResponseCodes.NO_PHONE_NUMBER_FOUND));
            }

            await _otpService.SendOtpAsync(payload.PhoneNumber, OtpPurpose.ONBOARDING);

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<ValidateAccountResponseDTO>> ValidateAccountAsync(ValidateAccountRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<ValidateAccountResponseDTO>();

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<ValidateAccountResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var validateCardResultTask = _postBridgeProvider.ValidateCardAsync(
                                       request.AccountNumber, request.CardPanPrefix,
                                       request.CardPanSurfix, request.CardPin
                                       );

            var customerDetailsResponseTask = GetCustomerAsync(request.AccountNumber);
            await Task.WhenAll(validateCardResultTask, customerDetailsResponseTask);

            var validateCardResult = await validateCardResultTask;

            if (!validateCardResult.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<ValidateAccountResponseDTO>>(validateCardResult.FaultType, validateCardResult.Error.ErrorCode, _messageProvider.GetMessage(validateCardResult.Error.ErrorCode));
            }

            var customerDetailsResponse = await customerDetailsResponseTask;
            if (!customerDetailsResponse.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<ValidateAccountResponseDTO>>(customerDetailsResponse.FaultType, customerDetailsResponse.Error.ErrorCode, _messageProvider.GetMessage(customerDetailsResponse.Error.ErrorCode));
            }

            var customerDetails = customerDetailsResponse.GetPayload();

            await _otpService.SendOtpAsync(customerDetails.PhoneNumber, OtpPurpose.ONBOARDING);

            var payload = new ValidateAccountResponseDTO
            {
                FirstName = customerDetails.FirstName,
                MiddleName = customerDetails.MiddleName,
                LastName = customerDetails.LastName,
                EmailAddress = customerDetails.EmailAddress,
                PhoneNumber = customerDetails.PhoneNumber,
                Gender = customerDetails.Gender,
                DateOfBirth = customerDetails.DateOfBirth
            };

            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }
        public async Task<BasicResponse> UsernameIsAvailableAsync(string username)
        {
            var response = new BasicResponse();
            var usernameIsAvailable = await _userDAO.UsernameIsAvailable(username);
            if (!usernameIsAvailable)
            {
                return ErrorResponse.Create<BasicResponse>(
                  FaultMode.INVALID_OBJECT_STATE, ResponseCodes.USERNAME_ALREADY_TAKEN,
                  _messageProvider.GetMessage(ResponseCodes.USERNAME_ALREADY_TAKEN));
            }
            response.IsSuccessful = true;
            return response;
        }


        private async Task<PayloadResponse<CustomerDetailsDTO>> GetCustomerAsync(string accountNumber)
        {
            var response = new PayloadResponse<CustomerDetailsDTO>(false);

            var cacheOptions = _cacheOptionsProvider.GetOptions(Shared.DistributedCache.CacheEnum.UserAccount);
            var cacheKey = $"{cacheOptions.Identifier}{accountNumber}";
            var customer = await _cacheProvider.Get<CustomerDetailsDTO>(cacheKey);
            if (customer != null)
            {
                response.IsSuccessful = true;
                response.SetPayload(customer);
                return response;
            }

            var serviceResponse = await _bankServiceProccessor.GetCustomerAsync(accountNumber);

            if (serviceResponse.IsSuccessful)
            {
                await _cacheProvider.Set(cacheKey, serviceResponse.GetPayload(), cacheOptions);
            }

            return serviceResponse;
        }

        private async Task<PayloadResponse<BvnDetailsDTO>> GetBvnAsync(string bvn)
        {
            var result = new PayloadResponse<BvnDetailsDTO>();
            var cacheOptions = _cacheOptionsProvider.GetOptions(Shared.DistributedCache.CacheEnum.Bvn);
            string bvnKey = $"{cacheOptions.Identifier}{bvn}"; //generate a hash of this key
            var cachedBvn = await _cacheProvider.Get<BvnDetailsDTO>(bvnKey);
            if (cachedBvn != null)
            {
                result.IsSuccessful = true;
                result.SetPayload(cachedBvn);
                return result;
            }

            result = await _bvnServiceProvider.GetBvnDetailsAsync(bvn);

            if (result.IsSuccessful)
            {
                await _cacheProvider.Set(bvnKey, result.GetPayload(), cacheOptions); // store for a day
            }

            return result;
        }

        private async Task<PayloadResponse<User>> CreateUserAsync(InitiateOnboardingRequestDTO request, string accountNumber = null)
        {
            var response = new PayloadResponse<User>(true);
            var passwordSalt = await _cryptoProvider.GenerateSaltAsync();
            var password = await _cryptoProvider.GenerateHashAsync(request.NewPassword.Password, passwordSalt);

            var user = new User
            {
                Bvn = request.Bvn,
                AccountNumber = request.IsExistingCustomer ? request.AccountNumber : accountNumber,
                Username = request.Username,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                EmailAddress = request.EmailAddress,
                DateOfBirth = Convert.ToDateTime(request.DateOfBirth),
                PhoneNumber = request.PhoneNumber,
                Gender = request.Gender,
                Title = request.Title,
                Password = password,
                PasswordSalt = passwordSalt,
                FailedLoginCount = 0,
                ProfileStatus = ProfileStatus.Inactive,
                OnboardingStatus = OnboardingStatus.Started
            };

            var ticket = _userDAO.Begin();
            _secretQuestionDAO.Join(ticket);
            try
            {
                user.Id = await _userDAO.Add(user);

                var securityQuestions = new List<SecretQuestion>();

                foreach (var securityQuestion in request.SecretQuestions)
                {
                    var salt = await _cryptoProvider.GenerateSaltAsync();
                    var hashedAnswer = await _cryptoProvider.GenerateHashAsync(securityQuestion.Answer.ToLower(), salt);
                    SecretQuestion newSecurityQuestion = new SecretQuestion
                    {
                        Question = securityQuestion.Question.ToLower(),
                        Answer = hashedAnswer,
                        AnswerSalt = salt,
                        UserId = user.Id,
                        QuestionReference = Guid.NewGuid().ToString()
                    };
                    securityQuestions.Add(newSecurityQuestion);
                }

                await _secretQuestionDAO.AddMany(securityQuestions);
                ticket.Commit();

                //notify
                _ = _notificationService.SendNotification(user, request.IsExistingCustomer ?
                      NotificationType.Onboarding : NotificationType.AccountOpening, NotificationMode.Email);

                response.IsSuccessful = true;
                response.SetPayload(user);
                return response;
            }
            catch (Exception)
            {
                ticket.Rollback();
                throw;
            }

        }

        public async Task<BasicResponse> AddPhoto(PhotoDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.FindByUsername(request.Username);
            if (user == null)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.USER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            };


            var docType = DocumentType.PICTURE;



            var photo = await _documentDAO.Find(user.Id, docType);

            var ticket = _userDAO.Begin();

            if (photo != null)
            {
                await _documentManager.UpdateDocumentAsync(photo.Path, request.Photo.RawData);
                user.OnboardingStatus = OnboardingStatus.PhotoAdded;
                await _userDAO.Update(user);
                ticket.Commit();
            }
            else
            {
                var reference = Guid.NewGuid().ToString();
                var fileName = $"{reference}.{request.Photo.Extension}";
                var filePath = $"{_settings.SelfieDirectory}{Path.DirectorySeparatorChar}{user.Id}";
                var file = await _documentManager.SaveDocumentAsync(filePath, fileName, request.Photo.RawData);

                try
                {
                    _documentDAO.Join(ticket);
                    await _documentDAO.Add(new Document
                    {
                        Path = file,
                        Reference = reference,
                        UserId = user.Id,
                        Type = docType,
                    });

                    user.OnboardingStatus = OnboardingStatus.PhotoAdded;
                    await _userDAO.Update(user);
                    ticket.Commit();

                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Error adding photo for {0}", new[] { request.Username });
                    _ = _documentManager.RemoveDocumentAsync($"{filePath}{Path.DirectorySeparatorChar}{fileName}");
                    ticket.Rollback();
                    return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                            ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
                }
            }



            response.IsSuccessful = true;
            return response;
        }
    }
}