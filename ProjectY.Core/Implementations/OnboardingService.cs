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
using Services_BVN;

namespace ProjectY.Middleware.Core.Implementations
{
    public class OnboardingService : IOnboardingService
    {
        private readonly IBnvServiceProvider _bvnServiceProvider;
        private readonly IOnboardingDAO _onboardingDAO;
        private readonly ILogger<OnboardingService> _logger;
        private readonly IUserDAO _userDAO;
        private readonly IOtpService _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IDeviceDAO _deviceDAO;
        private readonly IWalletServiceProvider _walletProvider;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly ICryptoProvider _cryptoProvider;

        public OnboardingService(
            IBnvServiceProvider bvnServiceProvider, IOnboardingDAO onboardingDAO, ILogger<OnboardingService> logger,
            IOtpService otpService, ISecretQuestionDAO secretQuestionDAO, IDeviceDAO deviceDAO, IWalletServiceProvider walletProvider,
            IMessageProvider messageProvider, IUserDAO userDAO, IValidators validators, ICryptoProvider cryptoProvider)
        {
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
            _deviceDAO = deviceDAO;
            _walletProvider = walletProvider;
            _messageProvider = messageProvider;
            _onboardingDAO = onboardingDAO;
            _logger = logger;
            _bvnServiceProvider = bvnServiceProvider;
            _userDAO = userDAO;
            _validators = validators;
            _cryptoProvider = cryptoProvider;
        }

        public async Task<BasicResponse> CompleteOnboarding(CompleteOnboardingDTO request)
        {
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
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        _messageProvider.GetMessage(ResponseCodes.INVALID_DOB_RANGE));
            }


            var IsValidPassword = await _validators.IsValidPasword(request.NewPassword.Password);
            if (!IsValidPassword)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_INPUT_PARAMETER,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT));
            }

            var customerExist = await _userDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customerExist != null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.CUSTOMER_ALREADY_EXIST,
                        $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_EXIST)}");
            };

            var onboarding = await _onboardingDAO.FindByPhoneNumber(request.PhoneNumber);
            if (onboarding == null)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.CUSTOMER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_NOT_FOUND)}");
            };

            if (string.IsNullOrEmpty(request.BVN))
            {
                var validationResponse = await _otpService.ValidateOtp(request.PhoneNumber, request.OTP, OtpPurpose.ONBOARDING);

                if (!validationResponse.IsSuccessful)
                {
                    return validationResponse;
                };
            }

           

            var passwordSalt = await _cryptoProvider.GenerateSalt();
            var password = await _cryptoProvider.GenerateHash(request.NewPassword.Password, passwordSalt);

            var walletCreationResponse = await _walletProvider.CreateWallet(new CreateWalletDTO()
            {
                EmailAddress = request.EmailAddress,
                FirstName = onboarding.FirstName,
                LastName = onboarding.LastName,
                MiddleName = onboarding.MiddleName,
                PhoneNumber = onboarding.PhoneNumber
            });

            if (!walletCreationResponse.IsSuccessful)
            {
                return walletCreationResponse;
            }

            var user = new User
            {
                PhoneNumber = request.PhoneNumber,
                BVN = request.BVN,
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
                ProfileStatus = ProfileStatus.Active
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


        public async Task<PayloadResponse<string>> InitiateOnboarding(InitiateOnboardingDTO request)
        {
            var response = new PayloadResponse<string>(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<string>>(FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            if (!(await _deviceDAO.IsAvailable(request.DeviceId)))
            {
                return ErrorResponse.Create<PayloadResponse<string>>(FaultMode.INVALID_OBJECT_STATE,
                    ResponseCodes.DEVICE_NOT_AVAILABLE, _messageProvider.GetMessage(ResponseCodes.DEVICE_NOT_AVAILABLE));
            }

            Onboarding existingOnboarding = await _onboardingDAO.FindByPhoneNumber(request.PhoneNumber);

            if (existingOnboarding == null)
            {
                if (!request.SourceIsBvn)
                {
                    await _otpService.SendOtp(request.PhoneNumber, OtpPurpose.ONBOARDING);
                }

                var onboarding = new Onboarding
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    MiddleName = request.MiddleName,
                    PhoneNumber = request.PhoneNumber,
                    OnboardingStatus = OnboardingStatus.Started,
                    Reference = Guid.NewGuid().ToString()
                };

                await _onboardingDAO.Add(onboarding);
                response.IsSuccessful = true;
                response.SetPayload(onboarding.Reference);
                return response;
            }
            else
            {
                if (existingOnboarding.OnboardingStatus == OnboardingStatus.Started)
                {
                    var customerExists = await _userDAO.FindByPhoneNumber(request.PhoneNumber) != null;

                    if (customerExists)
                    {
                        existingOnboarding.OnboardingStatus = OnboardingStatus.Completed;
                        await _onboardingDAO.Update(existingOnboarding);

                        return ErrorResponse.Create<PayloadResponse<string>>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CUSTOMER_ALREADY_EXIST, _messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_EXIST));
                    }
                    else
                    {
                        if (!request.SourceIsBvn)
                        {
                            await _otpService.SendOtp(request.PhoneNumber, OtpPurpose.ONBOARDING);
                        }

                        response.IsSuccessful = true;
                        response.SetPayload(existingOnboarding.Reference);
                        return response;
                    }
                }
                else
                {
                    return ErrorResponse.Create<PayloadResponse<string>>(
                      FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CUSTOMER_ALREADY_EXIST, _messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_EXIST));
                }
            }
        }

        public async Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, string dateOfBirth)
        {
            var response = new PayloadResponse<BvnDetailsDTO>(false);
            var result = await _bvnServiceProvider.ValidateBVN(bvn);

            if (result?.Result == null)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }


            DateTime dob = Convert.ToDateTime(dateOfBirth);
            DateTime bvnDob = Convert.ToDateTime(result.Result.DateOfBirth);
            if (!dob.Equals(bvnDob))
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }

            var phoneNumber = result?.Result?.PhoneNumber1 ?? result?.Result?.PhoneNumber2;

            if (string.IsNullOrEmpty(phoneNumber))
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_PHONE_NUMBER, _messageProvider.GetMessage(ResponseCodes.INVALID_PHONE_NUMBER));
            }

            _ = _otpService.SendOtp(phoneNumber, OtpPurpose.ONBOARDING);

            BvnDetailsDTO bvnDetails = new BvnDetailsDTO
            {
                FirstName = result.Result.FirstName,
                LastName = result.Result.LastName,
                MiddleName = result.Result.MiddleName,
                PhoneNumber = phoneNumber,
                Email = result.Result.Email,
                DateOfBirth = Convert.ToDateTime(result.Result.DateOfBirth),
                Gender = result.Result.Gender,
                Title = result.Result.Title
            };

            response.IsSuccessful = true;
            response.SetPayload(bvnDetails);
            return response;
        }
    }
}