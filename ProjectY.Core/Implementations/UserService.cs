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
using Microsoft.Extensions.Logging;

namespace ProjectY.Middleware.Core.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserDAO _userDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly ILogger<UserService> _logger;
        private readonly IOtpService _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IDeviceDAO _deviceDAO;

        public UserService(
                    IMessageProvider messageProvider, IValidators validators, ILogger<UserService> logger,
                   IUserDAO userDAO, ICryptoProvider cryptoProvider,
                    IOtpService otpService, ISecretQuestionDAO secretQuestionDAO, IDeviceDAO deviceDAO)
        {
            _userDAO = userDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _validators = validators;
            _logger = logger;
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
            _deviceDAO = deviceDAO;
        }

        public async Task<BasicResponse> AddPin(long userId, CreatePinDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse();

            if (!request.IsValid(out var source))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{source}");
            };

            var isValidPin = await _validators.IsValidPin(request.NewPin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT));

            }

            var user = await _userDAO.FindById(userId);


            var pinSalt = await _cryptoProvider.GenerateSalt();
            var pin = await _cryptoProvider.GenerateHash(request.NewPin.Pin, pinSalt);

            user.Pin = pin;
            user.PinSalt = pinSalt;

            await _userDAO.Update(user);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> ChangePassword(long userId, ChangePasswordDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse();

            if (!request.IsValid(out var source))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{source}");
            };

            var isNewPasswordValid = await _validators.IsValidPasword(request.NewPassword.Password);
            if (!isNewPasswordValid)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PASSWORD_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT)}");

            }

            var user = await _userDAO.FindById(userId);

            var verifyOldPassword = await _cryptoProvider.AreEqual(request.OldPassword, user.Password, user.PasswordSalt);
            if (!verifyOldPassword)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_OLD_PASSWORD,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_OLD_PASSWORD)}");
            }

            var verifyNewPassword = await _cryptoProvider.AreEqual(request.NewPassword.Password, user.Password, user.PasswordSalt);
            if (verifyNewPassword)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.OLD_PASSWORD_MATCH,
                        _messageProvider.GetMessage(ResponseCodes.OLD_PASSWORD_MATCH));

            }

            var newPasswordSalt = await _cryptoProvider.GenerateSalt();
            var newPasswordHash = await _cryptoProvider.GenerateHash(request.NewPassword.Password, newPasswordSalt);

            user.Password = newPasswordHash;
            user.PasswordSalt = newPasswordSalt;

            await _userDAO.Update(user);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> ChangePin(long userId, ChangePinDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse();

            if (!request.IsValid(out var source))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{source}");
            };

            var isValidPin = await _validators.IsValidPin(request.NewPin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT)}");

            }

            var user = await _userDAO.FindById(userId);

            var verifyOldPin = await _cryptoProvider.AreEqual(request.OldPin, user.Pin, user.PinSalt);
            if (!verifyOldPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_OLD_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_OLD_PIN)}");
            }

            var verifyNewPin = await _cryptoProvider.AreEqual(request.NewPin.Pin, user.Pin, user.PinSalt);
            if (verifyNewPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.OLD_PIN_MATCH,
                        _messageProvider.GetMessage(ResponseCodes.OLD_PIN_MATCH));

            }

            var newPinSalt = await _cryptoProvider.GenerateSalt();
            var newPinHash = await _cryptoProvider.GenerateHash(request.NewPin.Pin, newPinSalt);

            user.Pin = newPinHash;
            user.PinSalt = newPinSalt;

            await _userDAO.Update(user);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> GetPinStatus(long userId)
        {
            var response = new BasicResponse();

            var user = await _userDAO.FindById(userId);
            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.REQUEST_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND)}");
            };

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<InitiatePasswordResetResponseDTO>> InitiatePasswordReset(InitiatePasswordResetRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<InitiatePasswordResetResponseDTO>(false);

            if (!request.IsValid(out var source))
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{source}");
            };

            var user = await _userDAO.FindByUsername(request.Username);
            if (user == null)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(
                    FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                    ResponseCodes.USER_NOT_FOUND,
                    $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            };

            var device = await _deviceDAO.Find(request.DeviceId);
            if (device?.User == null || device.UserId != user.Id)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
                                 ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            }

            if (!device.IsActive)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
                    ResponseCodes.DEVICE_DISABLED, _messageProvider.GetMessage(ResponseCodes.DEVICE_DISABLED));
            }

            await _otpService.SendOtp(user.PhoneNumber, OtpPurpose.PASSWORD_RESET);

            var questions = await _secretQuestionDAO.FindByCustomerId(user.Id);
            var questionsList = questions.ToList();

            Random random = new Random();
            var questionNumber = (random.Next(1, questionsList.Count)) - 1;


            var result = new InitiatePasswordResetResponseDTO
            {
                PhoneNumber = user.PhoneNumber,
                Question = new QuestionDTO()
                {
                    QuestionReference = questionsList[questionNumber].QuestionReference,
                    Question = questionsList[questionNumber].Question,
                }
            };

            response.SetPayload(result);
            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> CompletePasswordReset(CompletePasswordResetDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse();

            if (!request.IsValid(out var source))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{source}");
            };

            var isNewPasswordValid = await _validators.IsValidPasword(request.NewPassword.Password);
            if (!isNewPasswordValid)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PASSWORD_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT)}");

            }

            var user = await _userDAO.FindByUsername(request.Username);

            if (user == null)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(
                    FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                    ResponseCodes.USER_NOT_FOUND,
                    $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            };

            var device = await _deviceDAO.Find(request.DeviceId);
            if (device?.User == null || device.UserId != user.Id)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
                                 ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            }

            if (!device.IsActive)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
                    ResponseCodes.DEVICE_DISABLED, _messageProvider.GetMessage(ResponseCodes.DEVICE_DISABLED));
            }


            var validationResponse = await _otpService.ValidateOtp(user.PhoneNumber, request.OTP, OtpPurpose.PASSWORD_RESET);

            if (!validationResponse.IsSuccessful)
            {
                return validationResponse;
            };

            var secretQuestion = await
                _secretQuestionDAO.FindByQuestionReference(request.Answer.QuestionReference);


            if (secretQuestion == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_QUESTIONS,
                       $"{_messageProvider.GetMessage(ResponseCodes.NO_QUESTIONS)}");
            }

            var verifySecretQuestion = await _cryptoProvider.AreEqual(request.Answer.Answer.ToLower(),
                secretQuestion.Answer, secretQuestion.AnswerSalt);
            if (!verifySecretQuestion)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INCORRECT_ANSWER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INCORRECT_ANSWER)}");
            }

            var newPasswordSalt = await _cryptoProvider.GenerateSalt();
            var newPasswordHash = await _cryptoProvider.GenerateHash(request.NewPassword.Password, newPasswordSalt);


            user.Password = newPasswordHash;
            user.PasswordSalt = newPasswordSalt;

            await _userDAO.Update(user);

            response.IsSuccessful = true;

            return response;
        }

        public async Task<PayloadResponse<InitiatePinResetResponseDTO>> InitiatePinReset(long userId)
        {

            var response = new PayloadResponse<InitiatePinResetResponseDTO>();

            var user = await _userDAO.FindById(userId);

            var questions = await _secretQuestionDAO.FindByCustomerId(user.Id);
            var questionsList = questions.ToList();

            Random random = new Random();
            var questionIndex = (random.Next(1, questionsList.Count)) - 1;

            var initiatePinResetResponseDTO = new InitiatePinResetResponseDTO
            {
                Question = new QuestionDTO()
                {
                    QuestionReference = questionsList[questionIndex].QuestionReference,
                    Question = questionsList[questionIndex].Question
                }
            };

            response.SetPayload(initiatePinResetResponseDTO);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> CompletePinReset(long userId, CompletePinResetDTO request)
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

            var isValidPin = await _validators.IsValidPin(request.NewPin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT)}");

            }

            var user = await _userDAO.FindById(userId); ;

            var secretQuestion = await _secretQuestionDAO.FindByQuestionReference(request.Answer.QuestionReference);

            if(secretQuestion == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_QUESTIONS,
                       $"{_messageProvider.GetMessage(ResponseCodes.NO_QUESTIONS)}");
            }
            var verifySecretQuestion = await _cryptoProvider.AreEqual(request.Answer.Answer.ToLower(),
                secretQuestion.Answer, secretQuestion.AnswerSalt);
            if (!verifySecretQuestion)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INCORRECT_ANSWER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INCORRECT_ANSWER)}");
            }

            var newPinSalt = await _cryptoProvider.GenerateSalt();
            var newPinHash = await _cryptoProvider.GenerateHash(request.NewPin.Pin, newPinSalt);

            user.Pin = newPinHash;
            user.PinSalt = newPinSalt;

            await _userDAO.Update(user);

            response.IsSuccessful = true;

            return response;
        }
    }
}
