using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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
        private readonly ILogger<OnboardingService> _logger;
        private readonly IUserDAO _userDAO;
        private readonly IOtpService _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IDeviceDAO _deviceDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly IAccountOpeningProvider _accountOpeningProvider;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IBankServiceProvider _bankServiceProvider;
        private readonly IPostBridgeProvider _postBridgeProvider;
        private readonly IDocumentDAO _documentDAO;
        private readonly SystemSettings _settings;
        private readonly IDocumentManager _documentManager;

        public OnboardingService(
            IBvnServiceProvider bvnServiceProvider, ILogger<OnboardingService> logger,
            IOtpService otpService, ISecretQuestionDAO secretQuestionDAO, IDeviceDAO deviceDAO, IDocumentManager documentManager, IDocumentDAO documentDAO, IOptions<SystemSettings> settings,
            IMessageProvider messageProvider, IUserDAO userDAO, IValidators validators, IAccountOpeningProvider accountOpeningProvider,
            ICryptoProvider cryptoProvider, IPostBridgeProvider postBridgeProvider, IBankServiceProvider bankServiceProvider)
        {
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
            _deviceDAO = deviceDAO;
            _messageProvider = messageProvider;
            _logger = logger;
            _bvnServiceProvider = bvnServiceProvider;
            _userDAO = userDAO;
            _validators = validators;
            _accountOpeningProvider = accountOpeningProvider;
            _cryptoProvider = cryptoProvider;
            _postBridgeProvider = postBridgeProvider;
            _bankServiceProvider = bankServiceProvider;
            _documentDAO = documentDAO;
            _settings = settings.Value;
            _documentManager = documentManager;
        }

        //public async Task<BasicResponse> CompleteOnboarding(CompleteOnboardingDTO request)
        //{
        //    _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

        //    var response = new BasicResponse();


        //    if (request.IsValid(out var sourceModel) == false)
        //    {
        //        return ErrorResponse.Create<BasicResponse>(
        //                FaultMode.CLIENT_INVALID_ARGUMENT,
        //                ResponseCodes.INVALID_INPUT_PARAMETER,
        //                $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
        //    };

        //    var usernameIsAvailable = await UsernameIsAvailable(request.Username);
        //    if (!usernameIsAvailable.IsSuccessful)
        //    {
        //        return ErrorResponse.Create<BasicResponse>(usernameIsAvailable.FaultType, usernameIsAvailable.Error);
        //    }
        //    //var isValidDOB = await _validators.IsValidDOB(request.DateOfBirth);
        //    //if (!isValidDOB)
        //    //{
        //    //    return ErrorResponse.Create<BasicResponse>(
        //    //            FaultMode.CLIENT_INVALID_ARGUMENT,
        //    //            ResponseCodes.INVALID_DOB,
        //    //            _messageProvider.GetMessage(ResponseCodes.INVALID_DOB));
        //    //}


        //    var IsValidPassword = await _validators.IsValidPasword(request.NewPassword.Password);
        //    if (!IsValidPassword)
        //    {
        //        return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_PASSWORD_FORMAT,
        //               _messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT));
        //    }



        //    //var onboarding = await _onboardingDAO.FindByDevice(request.DeviceId);
        //    //if (onboarding == null)
        //    //{
        //    //    return ErrorResponse.Create<BasicResponse>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.REQUEST_NOT_FOUND,
        //    //            $"{_messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND)}");
        //    //};

        //    //var passwordSalt = await _cryptoProvider.GenerateSalt();
        //    //var password = await _cryptoProvider.GenerateHash(request.NewPassword.Password, passwordSalt);


        //    //var user = new User
        //    //{
        //    //    PhoneNumber = onboarding.PhoneNumber,
        //    //    Bvn = onboarding.Bvn,
        //    //    FirstName = onboarding.FirstName,
        //    //    LastName = onboarding.LastName,
        //    //    MiddleName = onboarding.MiddleName,
        //    //    EmailAddress = onboarding.EmailAddress,
        //    //    DateOfBirth = onboarding.DateOfBirth,
        //    //    Gender = onboarding.Gender,
        //    //    Title = onboarding.Title,
        //    //    DateCreated = DateTime.Now,
        //    //    Password = password,
        //    //    PasswordSalt = passwordSalt,
        //    //    FailedLoginCount = 0,
        //    //    ProfileStatus = ProfileStatus.Active,
        //    //    Username = request.Username
        //    //};


        //    var ticket = _userDAO.Begin();
        //    _deviceDAO.Join(ticket);
        //    try
        //    {
        //        var userId = await _userDAO.Add(user);

        //        var device = new Device
        //        {
        //            DateCreated = DateTime.UtcNow,
        //            DeviceId = request.DeviceId,
        //            IsActive = true,
        //            UserId = userId,
        //            Model = request.DeviceModel
        //        };
        //        await _deviceDAO.Add(device);

        //    }
        //    catch (Exception e)
        //    {
        //        _logger.LogError(e, "Error completing onboarding for {0}", new[] { onboarding.PhoneNumber });
        //        ticket.Rollback();
        //        return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
        //                ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
        //    }
        //    response.IsSuccessful = true;
        //    return response;
        //}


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
                var bankDetails = await _bankServiceProvider.GetAccount(user.AccountNumber);

                if (!bankDetails.IsSuccessful)
                {
                    return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                      ResponseCodes.ACCOUNT_NOT_FOUND, _messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_FOUND));
                }
                user.Cif = bankDetails.GetPayload().Cif;

                var file = await _documentManager.SaveDocument(filePath, fileName, request.Signature.RawData);

                var signatureDocument = new Document
                {
                    Path = file,
                    Reference = reference,
                    UserId = user.Id,
                    Type = docType,
                    DateCreated = DateTime.Now
                };

                user.ProfileStatus = ProfileStatus.Active;
                user.OnboardingStatus = OnboardingStatus.Completed;

                var device = new Device
                {
                    DateCreated = DateTime.UtcNow,
                    DeviceId = request.DeviceId,
                    IsActive = true,
                    UserId = user.Id,
                    Model = request.DeviceModel
                };
                await _documentDAO.Add(signatureDocument);

                await _deviceDAO.Add(device);
                await _userDAO.Update(user);
                ticket.Commit();
                response.IsSuccessful = true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error completing onboarding for {0}", new[] { request.Username });
                _ = _documentManager.RemoveDocument($"{filePath}{Path.DirectorySeparatorChar}{fileName}");
                ticket.Rollback();

                return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                        ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }
          
            return response;
        }

        public async Task<BasicResponse> InitiateOnboarding(InitiateOnboardingRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            if (await _userDAO.BvnIsRegistered(request.Bvn))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BVN_ALREADY_REGISTERED, $"{_messageProvider.GetMessage(ResponseCodes.BVN_ALREADY_REGISTERED)} -{sourceModel}");
            }

            if (!(await _deviceDAO.IsAvailable(request.DeviceId)))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE,
                    ResponseCodes.DEVICE_NOT_AVAILABLE, _messageProvider.GetMessage(ResponseCodes.DEVICE_NOT_AVAILABLE));
            }

            if (!(await _userDAO.UsernameIsAvailable(request.Username)))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.USERNAME_ALREADY_TAKEN,
                        $"{_messageProvider.GetMessage(ResponseCodes.USERNAME_ALREADY_TAKEN)}");
            };

            var IsValidPassword = await _validators.IsValidPasword(request.NewPassword.Password);
            if (!IsValidPassword)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_PASSWORD_FORMAT,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT));
            }

            var passwordSalt = await _cryptoProvider.GenerateSalt();
            var password = await _cryptoProvider.GenerateHash(request.NewPassword.Password, passwordSalt);

            var user = new User
            {
                Bvn = request.Bvn,
                AccountNumber = request.AccountNumber ?? null,
                Username = request.Username,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                EmailAddress = request.EmailAddress,
                DateOfBirth = Convert.ToDateTime(request.DateOfBirth),
                PhoneNumber = request.PhoneNumber,
                Gender = request.Gender,
                Title = request.Title,
                DateCreated = DateTime.Now,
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
                    var salt = await _cryptoProvider.GenerateSalt();
                    var hashedAnswer = await _cryptoProvider.GenerateHash(securityQuestion.Answer.ToLower(), salt);
                    SecretQuestion newSecurityQuestion = new SecretQuestion
                    {
                        Question = securityQuestion.Question.ToLower(),
                        Answer = hashedAnswer,
                        AnswerSalt = salt,
                        UserId = user.Id,
                        DateCreated = DateTime.Now,
                        QuestionReference = Guid.NewGuid().ToString()
                    };
                    securityQuestions.Add(newSecurityQuestion);
                }

                await _secretQuestionDAO.AddMany(securityQuestions);
                ticket.Commit();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error starting onboarding for {0}", new[] { request.Username });
                ticket.Rollback();
                return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                        ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }

            if (!request.IsExistingCustomer)
            {
                var accountOpeningResponse = await _accountOpeningProvider.CreateAccount(request.Bvn, request.PhoneNumber, request.DateOfBirth);
                user.OnboardingStatus = OnboardingStatus.AccountCreated;
                user.AccountNumber = accountOpeningResponse.GetPayload().AccountNumber;
               await _userDAO.Update(user);

            }

            response.IsSuccessful = true;

            return response;

            //Onboarding existingOnboarding = await _onboardingDAO.FindByDevice(request.DeviceId);

            //if (existingOnboarding == null)
            //{


            //    var onboarding = new Onboarding
            //    {
            //        FirstName = request.FirstName, 
            //        LastName = request.LastName,
            //        MiddleName = request.MiddleName,
            //        PhoneNumber = request.PhoneNumber,
            //        DeviceId = request.DeviceId,
            //        DateOfBirth = Convert.ToDateTime(request.DateOfBirth),
            //        EmailAddress = request.EmailAddress,
            //        Gender = request.Gender,
            //        Title = request.Title,
            //        OnboardingStatus = OnboardingStatus.Started,
            //        Reference = Guid.NewGuid().ToString(),
            //        Bvn = request.Bvn,
            //        IsExistingCustomer = request.IsExistingCustomer,
            //        AccountNumber = request.AccountNumber
            //    };

            //    await _onboardingDAO.Add(onboarding);

            //    if (!request.IsExistingCustomer)
            //    {
            //        var accountOpeningResponse = await _accountOpeningProvider.CreateAccount(request.Bvn, request.PhoneNumber, request.DateOfBirth);

            //        if (!accountOpeningResponse.IsSuccessful)
            //        {
            //            return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(accountOpeningResponse.FaultType, accountOpeningResponse.Error);
            //        }

            //        onboarding.OnboardingStatus = OnboardingStatus.AccountCreated;
            //        onboarding.AccountNumber = accountOpeningResponse.GetPayload().AccountNumber;
            //        await _onboardingDAO.Update(onboarding);
            //    }

            //    response.IsSuccessful = true;
            //    response.SetPayload(new InitiateOnboardingResponseDTO { Reference = onboarding.Reference, AccountNumber = onboarding.AccountNumber });
            //    return response;
            //}
            //else
            //{
            //    if (new OnboardingStatus[] { OnboardingStatus.Started, OnboardingStatus.AccountCreated }.Contains(existingOnboarding.OnboardingStatus))
            //    {
            //        response.IsSuccessful = true;
            //        response.SetPayload(new InitiateOnboardingResponseDTO { Reference = existingOnboarding.Reference, AccountNumber = existingOnboarding.AccountNumber });
            //        return response;
            //    }
            //    else
            //    {
            //        return ErrorResponse.Create<PayloadResponse<InitiateOnboardingResponseDTO>>(
            //          FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_REQUEST_STATE, _messageProvider.GetMessage(ResponseCodes.INVALID_REQUEST_STATE));
            //    }
            //}
        }

        public async Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, string dateOfBirth)
        {
            _logger.LogInformation($"{nameof(bvn)} => {bvn}; {nameof(dateOfBirth)} => {dateOfBirth}");

            var response = new PayloadResponse<BvnDetailsDTO>(false);

            var bvnIsRegistered = await _userDAO.BvnIsRegistered(bvn);
            if (bvnIsRegistered)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.BVN_ALREADY_REGISTERED, _messageProvider.GetMessage(ResponseCodes.BVN_ALREADY_REGISTERED));
            }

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
                return ErrorResponse.Create<PayloadResponse<ValidateAccountResponseDTO>>(validateCardResult.FaultType, validateCardResult.Error);
            }

            var customerDetailsResponse = await _bankServiceProvider.GetCustomer(request.AccountNumber);
            if (!customerDetailsResponse.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<ValidateAccountResponseDTO>>(customerDetailsResponse.FaultType, customerDetailsResponse.Error);
            }

            var payload = customerDetailsResponse.GetPayload();

            await _otpService.SendOtp(payload.PhoneNumber, OtpPurpose.ONBOARDING);

            var customerDetails = new ValidateAccountResponseDTO
            {
                FirstName = payload.FirstName,
                MiddleName = payload.MiddleName,
                LastName = payload.LastName,
                EmailAddress = payload.EmailAddress,
                PhoneNumber = payload.PhoneNumber,
                Gender = payload.Gender,
                DateOfBirth = payload.DateOfBirth
            };

            response.SetPayload(customerDetails);
            response.IsSuccessful = true;
            return response;
        }
        public async Task<BasicResponse> UsernameIsAvailable(string username)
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
    }
}