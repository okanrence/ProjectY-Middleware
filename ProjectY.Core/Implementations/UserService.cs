using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core.Processors;
using Microsoft.Extensions.Options;

namespace ProjectY.Middleware.Core.Implementations
{
    public class UserService : CommonServices, IUserService
    {
        private readonly IUserDAO _userDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly ILogger<UserService> _logger;
        private readonly IOtpProcessor _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IDeviceDAO _deviceDAO;
        private readonly IPostBridgeProcessor _postBridgeProvider;

        public UserService(
                    IMessageProvider messageProvider, IValidators validators, ILogger<UserService> logger,
                   IUserDAO userDAO, ICryptoProvider cryptoProvider, IPostBridgeProcessor postBridgeProcessor,
                    IOtpProcessor otpService, ISecretQuestionDAO secretQuestionDAO, IDeviceDAO deviceDAO,
                    IOptions<SystemSettings> settings) : base(secretQuestionDAO,messageProvider,logger,cryptoProvider, userDAO, deviceDAO, settings)
        {
            _userDAO = userDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _validators = validators;
            _logger = logger;
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
            _deviceDAO = deviceDAO;
            _postBridgeProvider = postBridgeProcessor;
        }

        public async Task<BasicResponse> AddPinAsync(long userId, CreatePinDTO request)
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

            var isValidPin = await _validators.IsValidPinAsync(request.NewPin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT));

            }

            var user = await _userDAO.Find(userId);


            var pinSalt = await _cryptoProvider.GenerateSaltAsync();
            var pin = await _cryptoProvider.GenerateHashAsync(request.NewPin.Pin, pinSalt);

            user.Pin = pin;
            user.PinSalt = pinSalt;

            await _userDAO.Update(user);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> ChangePasswordAsync(long userId, ChangePasswordDTO request)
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

            var isNewPasswordValid = await _validators.IsValidPaswordAsync(request.NewPassword.Password);
            if (!isNewPasswordValid)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PASSWORD_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT)}");

            }

            var user = await _userDAO.Find(userId);

            var verifyOldPassword = await _cryptoProvider.AreEqualAsync(request.OldPassword, user.Password, user.PasswordSalt);
            if (!verifyOldPassword)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_OLD_PASSWORD,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_OLD_PASSWORD)}");
            }

            var verifyNewPassword = await _cryptoProvider.AreEqualAsync(request.NewPassword.Password, user.Password, user.PasswordSalt);
            if (verifyNewPassword)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.OLD_PASSWORD_MATCH,
                        _messageProvider.GetMessage(ResponseCodes.OLD_PASSWORD_MATCH));

            }

            var newPasswordSalt = await _cryptoProvider.GenerateSaltAsync();
            var newPasswordHash = await _cryptoProvider.GenerateHashAsync(request.NewPassword.Password, newPasswordSalt);

            user.Password = newPasswordHash;
            user.PasswordSalt = newPasswordSalt;

            await _userDAO.Update(user);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> ChangePinAsync(long userId, ChangePinDTO request)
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

            var isValidPin = await _validators.IsValidPinAsync(request.NewPin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT)}");

            }

            var user = await _userDAO.Find(userId);

            var verifyOldPin = await _cryptoProvider.AreEqualAsync(request.OldPin, user.Pin, user.PinSalt);
            if (!verifyOldPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_OLD_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_OLD_PIN)}");
            }

            var verifyNewPin = await _cryptoProvider.AreEqualAsync(request.NewPin.Pin, user.Pin, user.PinSalt);
            if (verifyNewPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.OLD_PIN_MATCH,
                        _messageProvider.GetMessage(ResponseCodes.OLD_PIN_MATCH));

            }

            var newPinSalt = await _cryptoProvider.GenerateSaltAsync();
            var newPinHash = await _cryptoProvider.GenerateHashAsync(request.NewPin.Pin, newPinSalt);

            user.Pin = newPinHash;
            user.PinSalt = newPinSalt;

            await _userDAO.Update(user);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> GetPinStatusAsync(long userId)
        {
            var response = new BasicResponse();

            var user = await _userDAO.Find(userId);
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

        public async Task<PayloadResponse<InitiatePasswordResetResponseDTO>> InitiatePasswordResetAsync(InitiatePasswordResetRequestDTO request)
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

            await _otpService.SendOtpAsync(user.PhoneNumber, OtpPurpose.PASSWORD_RESET);

            response.SetPayload(result);
            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> CompletePasswordResetAsync(CompletePasswordResetDTO request)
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

            var isNewPasswordValid = await _validators.IsValidPaswordAsync(request.NewPassword.Password);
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


            var validationResponse = await _otpService.ValidateOtpAsync(user.PhoneNumber, request.OTP, OtpPurpose.PASSWORD_RESET);

            if (!validationResponse.IsSuccessful)
            {
                return validationResponse;
            };

            var validateAnswerResponse = await ValidateAnswer(request.Answer);
            if (!validateAnswerResponse.IsSuccessful)
            {
                return validateAnswerResponse;
            }

            var newPasswordSalt = await _cryptoProvider.GenerateSaltAsync();
            var newPasswordHash = await _cryptoProvider.GenerateHashAsync(request.NewPassword.Password, newPasswordSalt);


            user.Password = newPasswordHash;
            user.PasswordSalt = newPasswordSalt;

            await _userDAO.Update(user);

            response.IsSuccessful = true;

            return response;
        }

        public async Task<PayloadResponse<InitiatePinResetResponseDTO>> InitiatePinResetAsync(long userId)
        {

            var response = new PayloadResponse<InitiatePinResetResponseDTO>();

            var user = await _userDAO.Find(userId);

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

        public async Task<BasicResponse> CompletePinResetAsync(long userId, CompletePinResetDTO request)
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

            var isValidPin = await _validators.IsValidPinAsync(request.NewPin.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT)}");

            }

            var user = await _userDAO.Find(userId); ;

            var validateAnswerResponse = await ValidateAnswer(request.Answer);
            if (!validateAnswerResponse.IsSuccessful)
            {
                return validateAnswerResponse;
            }


            var newPinSalt = await _cryptoProvider.GenerateSaltAsync();
            var newPinHash = await _cryptoProvider.GenerateHashAsync(request.NewPin.Pin, newPinSalt);

            user.Pin = newPinHash;
            user.PinSalt = newPinSalt;

            await _userDAO.Update(user);

            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> InitiateSecreteQuestionResetAsync(InitiateSecretQuestionResetRequestDTO request)
        {
            var response = new BasicResponse(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var device = await _deviceDAO.Find(request.DeviceId);
            if (device?.User == null)
            {
                //If the device is not tied to any user it cant be used to change secrete question.
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
                                 ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            }

            if (!device.IsActive)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
                    ResponseCodes.DEVICE_DISABLED, _messageProvider.GetMessage(ResponseCodes.DEVICE_DISABLED));
            }

            var validateCardResult = await _postBridgeProvider.ValidateCardAsync(
                                        device.User.AccountNumber, request.CardPanPrefix,
                                        request.CardPanSuffix, request.CardPin
                                        );
            if (!validateCardResult.IsSuccessful)
            {
                return ErrorResponse.Create<BasicResponse>(
                        validateCardResult.FaultType,
                        validateCardResult.Error.ErrorCode,
                        _messageProvider.GetMessage(validateCardResult.Error.ErrorCode));
            }

            await _otpService.SendOtpAsync(device.User.PhoneNumber, OtpPurpose.QUESTIONS_RESET);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> CompleteSecreteQuestionResetAsync(CompleteSecretQuestionResetRequestDTO request)
        {
            var response = new BasicResponse(false);


            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var device = await _deviceDAO.Find(request.DeviceId);
            if (device?.User == null)
            {
                //If the device is not tied to any user it cant be used to change secrete question.
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
                                 ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            }

            if (!device.IsActive)
            {
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
                    ResponseCodes.DEVICE_DISABLED, _messageProvider.GetMessage(ResponseCodes.DEVICE_DISABLED));
            }

            var validationResponse = await _otpService.ValidateOtpAsync(device.User.PhoneNumber, request.OTP, OtpPurpose.QUESTIONS_RESET);
            if (!validationResponse.IsSuccessful)
            {
                return validationResponse;
            };

            var ticket = _secretQuestionDAO.Begin();

            try
            {
                await _secretQuestionDAO.Delete(device.User.Id);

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
                        UserId = device.User.Id,
                        DateCreated = DateTime.Now,
                        QuestionReference = Guid.NewGuid().ToString()
                    };
                    securityQuestions.Add(newSecurityQuestion);
                }

                await _secretQuestionDAO.AddMany(securityQuestions);
            }
            catch (Exception e)
            {
                _logger.LogError("Error resetting secret questions: {0}", e );
                ticket.Rollback();
                return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                        ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<GetDevicesResponseDTO>>> GetDevicesAsync(long userId)
        {
            var response = new PayloadResponse<IEnumerable<GetDevicesResponseDTO>>(false);

            var devices = await _deviceDAO.FindByUserId(userId);

            List<GetDevicesResponseDTO> getDevicesResponseDTO = new List<GetDevicesResponseDTO>();
            var deviceResponse = new GetDevicesResponseDTO();
            
            foreach (var device in devices)
            {
                deviceResponse.DeviceModel = device.Model;
                getDevicesResponseDTO.Add(deviceResponse);
            }

            response.IsSuccessful = true;
            response.SetPayload(getDevicesResponseDTO);
            return response;
        }

        public async Task<PayloadResponse<InitiateActivateDeviceResponseDTO>> InitiateActivateDeviceAsync(InitiateActivateDeviceRequestDTO request)
        {
            var response = new PayloadResponse<InitiateActivateDeviceResponseDTO>(false);

            //var activateDeviceValidation = await ActivateDeviceCommonValidation<InitiateActivateDeviceRequestDTO>(request);
            var activateDeviceValidation = await ActivateDeviceCommonValidation(request);

            if (!activateDeviceValidation.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateActivateDeviceResponseDTO>>(
                        activateDeviceValidation.FaultType, activateDeviceValidation.Error.ErrorCode, activateDeviceValidation.Error.Description);
            }

            var validationResult = activateDeviceValidation.GetPayload();
            var questions = await _secretQuestionDAO.FindByCustomerId(validationResult.user.Id);
            var questionsList = questions.ToList();

            Random random = new Random();
            var questionIndex = (random.Next(1, questionsList.Count)) - 1;

            var initiateActivateDeviceResponseDTO = new InitiateActivateDeviceResponseDTO
            {
                    QuestionReference = questionsList[questionIndex].QuestionReference,
                    Question = questionsList[questionIndex].Question
                
            };

            await _otpService.SendOtpAsync(validationResult.user.PhoneNumber, OtpPurpose.ADD_DEVICE);

            response.SetPayload(initiateActivateDeviceResponseDTO);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> CompleteActivateDeviceAsync(CompleteActivateDeviceRequestDTO request)
        {
            var response = new BasicResponse(false);

            //var activateDeviceValidation = await ActivateDeviceCommonValidation<CompleteActivateDeviceRequestDTO>(request);
            var activateDeviceValidation = await ActivateDeviceCommonValidation(request);

            if (!activateDeviceValidation.IsSuccessful)
            {
                return ErrorResponse.Create<BasicResponse>(
                        activateDeviceValidation.FaultType, activateDeviceValidation.Error.ErrorCode, activateDeviceValidation.Error.Description);
            }

            var validationResult = activateDeviceValidation.GetPayload();

            var validateOTPResponse = await _otpService.ValidateOtpAsync(validationResult.user.PhoneNumber, request.OTP, OtpPurpose.ADD_DEVICE);
            if (!validateOTPResponse.IsSuccessful)
            {
                return validateOTPResponse;
            };

            var validateAnswerResponse = await ValidateAnswer(request.Answer);
            if (!validateAnswerResponse.IsSuccessful)
            {
                return validateAnswerResponse;
            }

            var device = new Device
            {
                DateCreated = DateTime.UtcNow,
                DeviceId = request.DeviceId,
                IsActive = true,
                UserId = validationResult.user.Id,
                Model = request.DeviceModel
            };

            await _deviceDAO.Add(device);

            response.IsSuccessful = true;
            return response;
        }

        
    }
}
