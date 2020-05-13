using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;

namespace ProjectY.Middleware.Core.Implementations
{
    public class OnboardingService : IOnboardingService
    {
        private readonly IBvnServiceProvider _bvnServiceProvider;
        private readonly IOnboardingDAO _onboardingDAO;
        private readonly ILogger<OnboardingService> _logger;
        private readonly IUserDAO _userDAO;
        private readonly IOtpService _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IDeviceDAO _deviceDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IBankServiceProvider _bankServiceProvider;
        private readonly IPostBridgeProvider _postBridgeProvider;

        public OnboardingService(
            IBvnServiceProvider bvnServiceProvider, IOnboardingDAO onboardingDAO, ILogger<OnboardingService> logger,
            IOtpService otpService, ISecretQuestionDAO secretQuestionDAO, IDeviceDAO deviceDAO,
            IMessageProvider messageProvider, IUserDAO userDAO, IValidators validators,
            ICryptoProvider cryptoProvider, IPostBridgeProvider postBridgeProvider, IBankServiceProvider bankServiceProvider)
        {
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
            _deviceDAO = deviceDAO;
            _messageProvider = messageProvider;
            _onboardingDAO = onboardingDAO;
            _logger = logger;
            _bvnServiceProvider = bvnServiceProvider;
            _userDAO = userDAO;
            _validators = validators;
            _cryptoProvider = cryptoProvider;
            _postBridgeProvider = postBridgeProvider;
            _bankServiceProvider = bankServiceProvider;
        }

        public async Task<BasicResponse> CompleteOnboarding(CompleteOnboardingDTO request)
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


            var isValidDOB = await _validators.IsValidDOB(request.DateOfBirth);
            if (!isValidDOB)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_DOB,
                        _messageProvider.GetMessage(ResponseCodes.INVALID_DOB));
            }


            var IsValidPassword = await _validators.IsValidPasword(request.NewPassword.Password);
            if (!IsValidPassword)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_PASSWORD_FORMAT,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT));
            }

            var customerExist = await _userDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customerExist != null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.USER_ALREADY_EXIST,
                        $"{_messageProvider.GetMessage(ResponseCodes.USER_ALREADY_EXIST)}");
            };

            var onboarding = await _onboardingDAO.FindByPhoneNumber(request.PhoneNumber);
            if (onboarding == null)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.REQUEST_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND)}");
            };


            var passwordSalt = await _cryptoProvider.GenerateSalt();
            var password = await _cryptoProvider.GenerateHash(request.NewPassword.Password, passwordSalt);


            var user = new User
            {
                PhoneNumber = request.PhoneNumber,
                BVN = request.Bvn,
                FirstName = onboarding.FirstName,
                LastName = onboarding.LastName,
                MiddleName = onboarding.MiddleName,
                EmailAddress = request.EmailAddress,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                Title = request.Title,
                DateCreated = DateTime.Now,
                Password = password,
                PasswordSalt = passwordSalt,
                FailedLoginCount = 0,
                ProfileStatus = ProfileStatus.Active,
                Username = onboarding.Username
            };


            var ticket = _userDAO.Begin();
            _secretQuestionDAO.Join(ticket);
            _onboardingDAO.Join(ticket);
            _deviceDAO.Join(ticket);
            try
            {
                var userId = await _userDAO.Add(user);

                var device = new Device
                {
                    DateCreated = DateTime.UtcNow,
                    DeviceId = request.DeviceId,
                    IsActive = true,
                    UserId = userId,
                    Model = request.DeviceModel
                };
                await _deviceDAO.Add(device);

                var securityQuestions = new List<SecretQuestion>();

                foreach (var securityQuestion in request.SecretQuestions)
                {
                    var salt = await _cryptoProvider.GenerateSalt();
                    var hashedAnswer = await _cryptoProvider.GenerateHash(securityQuestion.Answer, salt);
                    SecretQuestion newSecurityQuestion = new SecretQuestion
                    {
                        Question = securityQuestion.Question.ToLower(),
                        Answer = hashedAnswer,
                        AnswerSalt = salt,
                        UserId = userId,
                        DateCreated = DateTime.Now,
                        QuestionReference = Guid.NewGuid().ToString()
                    };
                    securityQuestions.Add(newSecurityQuestion);
                }

                await _secretQuestionDAO.AddMany(securityQuestions);

                onboarding.OnboardingStatus = OnboardingStatus.Completed;
                await _onboardingDAO.Update(onboarding);
                ticket.Commit();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error completing onboarding for {0}", new[] { request.PhoneNumber });
                ticket.Rollback();
                return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                        ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }
            response.IsSuccessful = true;
            return response;
        }


        public async Task<PayloadResponse<InitiateOnboardingResponseDTO>> InitiateOnboarding(InitiateOnboardingDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<InitiateOnboardingResponseDTO>(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            if (!(await _deviceDAO.IsAvailable(request.DeviceId)))
            {
                return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
                    ResponseCodes.DEVICE_NOT_AVAILABLE, _messageProvider.GetMessage(ResponseCodes.DEVICE_NOT_AVAILABLE));
            }

            Onboarding existingOnboarding = await _onboardingDAO.FindByPhoneNumber(request.PhoneNumber);

            if (existingOnboarding == null)
            {
                Onboarding existingUsername = await _onboardingDAO.FindByUsername(request.Username);
                if (existingUsername == null)
                {
                    var onboarding = new Onboarding
                    {
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        MiddleName = request.MiddleName,
                        PhoneNumber = request.PhoneNumber,
                        Username = request.Username,
                        OnboardingStatus = OnboardingStatus.Started,
                        Reference = Guid.NewGuid().ToString(),
                        BVN = request.Bvn,
                        IsExistingCustomer = request.IsExistingCustomer
                    };

                    await _onboardingDAO.Add(onboarding);
                    response.IsSuccessful = true;
                    response.SetPayload(new InitiateOnboardingResponseDTO { Reference = onboarding.Reference });
                    return response;
                }
                else
                {
                    return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(
                        FaultMode.INVALID_OBJECT_STATE, ResponseCodes.USERNAME_ALREADY_TAKEN,
                        _messageProvider.GetMessage(ResponseCodes.USERNAME_ALREADY_TAKEN)
                    );
                }
            }

            else
            {
                if (existingOnboarding.OnboardingStatus == OnboardingStatus.Started)
                {
                    response.IsSuccessful = true;
                    response.SetPayload(new InitiateOnboardingResponseDTO { Reference = existingOnboarding.Reference });
                    return response;
                }
                else
                {
                    return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(
                      FaultMode.INVALID_OBJECT_STATE, ResponseCodes.USER_ALREADY_EXIST, _messageProvider.GetMessage(ResponseCodes.USER_ALREADY_EXIST));
                }
            }
        }

        public async Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, string dateOfBirth)
        {
            _logger.LogInformation($"{nameof(bvn)} => {bvn}; {nameof(dateOfBirth)} => {dateOfBirth}");

            var response = new PayloadResponse<BvnDetailsDTO>(false);
            var result = await _bvnServiceProvider.GetBVNDetails(bvn);

            if (!result.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }

            var payload = result.GetPayload();
            DateTime dob = Convert.ToDateTime(dateOfBirth);
            DateTime bvnDob = Convert.ToDateTime(payload.DateOfBirth);
            if (!dob.Equals(bvnDob))
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }

            if (string.IsNullOrEmpty(payload.PhoneNumber))
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.NO_PHONE_NUMBER_FOUND, _messageProvider.GetMessage(ResponseCodes.NO_PHONE_NUMBER_FOUND));
            }

            await _otpService.SendOtp(payload.PhoneNumber, OtpPurpose.ONBOARDING);

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<ValidateAccountResponseDTO>> ValidateAccount(ValidateAccountRequestDTO request)
        {
            var response = new PayloadResponse<ValidateAccountResponseDTO>();

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<ValidateAccountResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var validateCardResult = await _postBridgeProvider.ValidateCard(
                                        request.AccountNumber, request.CardPanPrefix,
                                        request.CardPanSurfix, request.CardPin
                                        );

            if (!validateCardResult.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<ValidateAccountResponseDTO>>(
                        validateCardResult.FaultType,
                        validateCardResult.Error.ErrorCode,
                        validateCardResult.Error.Description
                        );
            }

            var getCustomerDetails = await _bankServiceProvider.GetCustomer(request.AccountNumber);
            if (!getCustomerDetails.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<ValidateAccountResponseDTO>>(
                    getCustomerDetails.FaultType,
                    getCustomerDetails.Error.ErrorCode,
                    getCustomerDetails.Error.Description
                    );
            }

            var customerPayload = getCustomerDetails.GetPayload();
            var customerDetails = new ValidateAccountResponseDTO
            {
                FirstName = customerPayload.FirstName,
                MiddleName = customerPayload.MiddleName,
                LastName = customerPayload.LastName,
                EmailAddress = customerPayload.EmailAddress,
                PhoneNumber = customerPayload.PhoneNumber,
                Gender = customerPayload.Gender,
                DateOfBirth = customerPayload.DateOfBirth
            };

            response.SetPayload(customerDetails);
            response.IsSuccessful = true;
            return response;
        }
        public async Task<BasicResponse> VerifyUsername(string username)
        {
            var response = new BasicResponse();
            Onboarding existingUsername = await _onboardingDAO.FindByUsername(username);
            if (existingUsername != null)
            {
                return ErrorResponse.Create<BasicResponse>(
                  FaultMode.INVALID_OBJECT_STATE, ResponseCodes.USERNAME_ALREADY_TAKEN,
                  _messageProvider.GetMessage(ResponseCodes.USERNAME_ALREADY_TAKEN));
            }
            response.IsSuccessful = true;
            return response;
        }
    }
}