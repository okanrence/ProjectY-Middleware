using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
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
        private readonly ICustomerDAO _customerDAO;
        private readonly IOtpService _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly ICryptoProvider _cryptoProvider;
        private bool IsPinSet;

        public OnboardingService(
            IBnvServiceProvider bvnServiceProvider, IOnboardingDAO onboardingDAO, IOtpService otpService, ISecretQuestionDAO secretQuestionDAO,
            IMessageProvider messageProvider, ICustomerDAO customerDAO, IValidators validators, ICryptoProvider cryptoProvider)
        {
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
            _messageProvider = messageProvider;
            _onboardingDAO = onboardingDAO;
            _bvnServiceProvider = bvnServiceProvider;
            _customerDAO = customerDAO;
            _validators = validators;
            _cryptoProvider = cryptoProvider;
            IsPinSet = true;
        }

        public async Task<BasicResponse> AddPin(PinDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isValidPin = await _validators.IsValidPin(request.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT, 
                        ResponseCodes.INVALID_PIN_FORMAT,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT));

            }

            var customerExist = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customerExist != null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.CUSTOMER_ALREADY_EXIST,
                        $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_EXIST)}");
            };

            var pinSalt = await _cryptoProvider.GenerateSalt();
            var pin = await _cryptoProvider.GenerateHash(request.Pin, pinSalt);

            var customer = new Customer
            {
                PhoneNumber = request.PhoneNumber,
                Pin = pin,
                PinSalt = pinSalt
            };

            await _customerDAO.UpdatePin(customer);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<PayloadResponse<bool>> PinStatus(string PhoneNumber)
        {
            var response = new PayloadResponse<bool>();
            

            if (String.IsNullOrEmpty(PhoneNumber))
            {
                return ErrorResponse.Create<PayloadResponse<bool>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        "Phone Number is required.");
            };

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);
            if (customer == null)
            {
                return ErrorResponse.Create<PayloadResponse<bool>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND, 
                        ResponseCodes.CUSTOMER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_NOT_FOUND)}");
            };
            if (customer.Pin == null || customer.PinSalt == null)
            {
                this.IsPinSet = false;
            }

            response.SetPayload(this.IsPinSet);
            response.IsSuccessful = true;
            return response;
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

            if (request.DateOfBirth != null)
            {
                var isValidDOB = await _validators.IsValidDOB(request.DateOfBirth.ToString());
                if (!String.IsNullOrEmpty(isValidDOB))
                {
                    return ErrorResponse.Create<BasicResponse>(
                            FaultMode.CLIENT_INVALID_ARGUMENT,
                            ResponseCodes.INVALID_INPUT_PARAMETER,
                           _messageProvider.GetMessage(isValidDOB));
                }
            }

            var IsValidPassword = await _validators.IsValidPasword(request.Password);
            if (!IsValidPassword)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_INPUT_PARAMETER,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT));
            }

            var customerExist = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);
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

            var validationResponse = await _otpService.ValidateOtp(request.PhoneNumber, request.OTP, OtpPurpose.ONBOARDING);

            if (!validationResponse.IsSuccessful)
            {
                return validationResponse;
            };

            var passwordSalt = await _cryptoProvider.GenerateSalt();
            var password = await _cryptoProvider.GenerateHash(request.Password, passwordSalt);

            var customer = new Customer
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
                PasswordSalt = passwordSalt
            };


            var ticket = _customerDAO.Begin();
            _secretQuestionDAO.Join(ticket);

            var customerId = await _customerDAO.Add(customer);

            var securityQuestions = new List<SecretQuestion>();

            foreach (var securityQuestion in request.SecretQuestions)
            {
                var salt = await _cryptoProvider.GenerateSalt();
                var hashedAnswer = await _cryptoProvider.GenerateHash(securityQuestion.Answer, salt);
                SecretQuestion newSecurityQuestion = new SecretQuestion
                {
                    Question = securityQuestion.Question,
                    Answer = hashedAnswer,
                    AnswerSalt = salt,
                    UserId = customerId,
                    DateCreated = DateTime.Now
                };
                securityQuestions.Add(newSecurityQuestion);
            }

            await _secretQuestionDAO.AddMany(securityQuestions);

            onboarding.OnboardingStatus = OnboardingStatus.Completed;
            await _onboardingDAO.Update(onboarding);
            ticket.Commit();
            response.IsSuccessful = true;
            return response;
        }


        public async Task<PayloadResponse<string>> InitiateOnboarding(InitiateOnboardingDTO request)
        {
            var response = new PayloadResponse<string>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<string>>(FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };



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
                    var customerExists = await _customerDAO.FindByPhoneNumber(request.PhoneNumber) != null;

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
            var result = await _bvnServiceProvider.ValidateBVN(bvn);

            var response = new PayloadResponse<BvnDetailsDTO>(false);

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