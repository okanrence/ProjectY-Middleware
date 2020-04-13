using ProjectY.Core.DTOs;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace ProjectY.Middleware.Core.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerDAO _customerDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly IOtpService _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;

        public CustomerService(
                    IMessageProvider messageProvider, IValidators validators, 
                    ICustomerDAO customerDAO, ICryptoProvider cryptoProvider,
                    IOtpService otpService, ISecretQuestionDAO secretQuestionDAO)
        {
            _customerDAO = customerDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _validators = validators;
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
        }

        public async Task<BasicResponse> AddPin(string phoneNumber, CreatePinDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isValidPin = await _validators.IsValidPin(request.CreatePin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT));

            }

            var customer = await _customerDAO.FindByPhoneNumber(phoneNumber);


            var pinSalt = await _cryptoProvider.GenerateSalt();
            var pin = await _cryptoProvider.GenerateHash(request.CreatePin.Pin, pinSalt);

            customer.Pin = pin;
            customer.PinSalt = pinSalt;

            await _customerDAO.Update(customer);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> ChangePassword(string PhoneNumber, ChangePasswordDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isNewPasswordValid = await _validators.IsValidPasword(request.ChangePassword.Password);
            if (!isNewPasswordValid)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PASSWORD_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT)}");

            }

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);

            var verifyOldPassword = await _cryptoProvider.AreEqual(request.OldPassword, customer.Password, customer.PasswordSalt);
            if (!verifyOldPassword)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_OLD_PASSWORD,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_OLD_PASSWORD)}");
            }

            var verifyNewPassword = await _cryptoProvider.AreEqual(request.ChangePassword.Password, customer.Password, customer.PasswordSalt);
            if (verifyNewPassword)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.OLD_PASSWORD_MATCH,
                        _messageProvider.GetMessage(ResponseCodes.OLD_PASSWORD_MATCH));

            }

            var newPasswordSalt = await _cryptoProvider.GenerateSalt();
            var newPasswordHash = await _cryptoProvider.GenerateHash(request.ChangePassword.Password, newPasswordSalt);

            customer.Password = newPasswordHash;
            customer.PasswordSalt = newPasswordSalt;

            await _customerDAO.Update(customer);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> ChangePin(string PhoneNumber, ChangePinDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isValidPin = await _validators.IsValidPin(request.ChangePin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT)}");

            }

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);
            if (string.IsNullOrEmpty(customer.Pin))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.NO_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.NO_PIN)}");
            };

            var verifyOldPin = await _cryptoProvider.AreEqual(request.OldPin, customer.Pin, customer.PinSalt);
            if (!verifyOldPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_OLD_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_OLD_PIN)}");
            }

            var verifyNewPin = await _cryptoProvider.AreEqual(request.ChangePin.Pin, customer.Pin, customer.PinSalt);
            if (verifyNewPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.OLD_PIN_MATCH,
                        _messageProvider.GetMessage(ResponseCodes.OLD_PIN_MATCH));

            }

            var newPinSalt = await _cryptoProvider.GenerateSalt();
            var newPinHash = await _cryptoProvider.GenerateHash(request.ChangePin.Pin, newPinSalt);

            customer.Pin = newPinHash;
            customer.PinSalt = newPinSalt;

            await _customerDAO.Update(customer);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> GetPinStatus(string PhoneNumber)
        {
            var response = new BasicResponse();

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);
            if (string.IsNullOrEmpty(customer.Pin))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.NO_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.NO_PIN)}");
            };

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<InitiatePasswordResetResponseDTO>> InitiatePasswordReset(
            InitiatePasswordResetRequestDTO request)
        {
            var response = new PayloadResponse<InitiatePasswordResetResponseDTO>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var customer = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customer == null)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(
                    FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                    ResponseCodes.CUSTOMER_NOT_FOUND,
                    $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_NOT_FOUND)}");
            };

            _ = await _otpService.SendOtp(request.PhoneNumber, OtpPurpose.PASSWORD_RESET);

            var questions = await _secretQuestionDAO.FindByCustomerId(customer.Id);
            var questionsList = questions.ToList();

            Random random = new Random();
            var questionNumber = (random.Next(1, questionsList.Count)) - 1;

            var SecurityQuestion = new QuestionDTO()
            {
                QuestionReference = questionsList[questionNumber].QuestionReference,
                Question = questionsList[questionNumber].Question,
                Answer = null
            };

            var initiatePasswordResetResponseDTO = new InitiatePasswordResetResponseDTO
            {
                Question = SecurityQuestion
            };

            response.SetPayload(initiatePasswordResetResponseDTO);
            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> CompletePasswordReset(CompletePasswordResetDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isNewPasswordValid = await _validators.IsValidPasword(request.ResetPassword.Password);
            if (!isNewPasswordValid)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PASSWORD_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT)}");

            }

            var validationResponse = await _otpService.ValidateOtp(request.PhoneNumber, request.OTP, OtpPurpose.PASSWORD_RESET);

            if (!validationResponse.IsSuccessful)
            {
                return validationResponse;
            };

            var securityQuestion = await 
                _secretQuestionDAO.FindByQuestionReference(request.Question.QuestionReference);

            var verifySercurityAnswer = await _cryptoProvider.AreEqual(request.Question.Answer, 
                securityQuestion.Answer, securityQuestion.AnswerSalt);
            if (!verifySercurityAnswer)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INCORRECT_ANSWER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INCORRECT_ANSWER)}");
            }

            var newPasswordSalt = await _cryptoProvider.GenerateSalt();
            var newPasswordHash = await _cryptoProvider.GenerateHash(request.ResetPassword.Password, newPasswordSalt);

            var customer = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);

            customer.Password = newPasswordHash;
            customer.PasswordSalt = newPasswordSalt;

            await _customerDAO.Update(customer);

            response.IsSuccessful = true;

            return response;
        }

        public async Task<PayloadResponse<InitiatePinResetResponseDTO>> InitiatePinReset(string PhoneNumber)
        {
            var response = new PayloadResponse<InitiatePinResetResponseDTO>();

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);
            if (string.IsNullOrEmpty(customer.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePinResetResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.NO_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.NO_PIN)}");
            };

            var questions = await _secretQuestionDAO.FindByCustomerId(customer.Id);
            var questionsList = questions.ToList();

            Random random = new Random();
            var questionNumber = (random.Next(1, questionsList.Count)) - 1;

            var SecurityQuestion = new QuestionDTO()
            {
                QuestionReference = questionsList[questionNumber].QuestionReference,
                Question = questionsList[questionNumber].Question,
                Answer = null
            };

            var initiatePinResetResponseDTO = new InitiatePinResetResponseDTO
            {
                Question = SecurityQuestion
            };

            response.SetPayload(initiatePinResetResponseDTO);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> CompletePinReset(string PhoneNumber, CompletePinResetDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isValidPin = await _validators.IsValidPin(request.ResetPin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT)}");

            }

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);
            if (string.IsNullOrEmpty(customer.Pin))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.NO_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.NO_PIN)}");
            };

            var securityQuestion = await _secretQuestionDAO.FindByQuestionReference(request.Question.QuestionReference);

            var verifySercurityAnswer = await _cryptoProvider.AreEqual(request.Question.Answer,
                securityQuestion.Answer, securityQuestion.AnswerSalt);
            if (!verifySercurityAnswer)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INCORRECT_ANSWER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INCORRECT_ANSWER)}");
            }

            var newPinSalt = await _cryptoProvider.GenerateSalt();
            var newPinHash = await _cryptoProvider.GenerateHash(request.ResetPin.Pin, newPinSalt);

            customer.Pin = newPinHash;
            customer.PinSalt = newPinSalt;

            await _customerDAO.Update(customer);

            response.IsSuccessful = true;

            return response;
        }
    }
}
