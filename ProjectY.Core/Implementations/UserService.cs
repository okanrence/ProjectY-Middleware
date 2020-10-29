using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Processors;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Core.Processors;

namespace ProjectY.Middleware.Core.Implementations
{
    public class UserService : CommonServices, IUserService
    {
        private readonly IUserDAO _userDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;
        private readonly ILogger<UserService> _logger;
        private readonly IOtpService _otpService;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IDeviceDAO _deviceDAO;
        private readonly IReleasedDeviceDAO _releasedDeviceDAO;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;
        private readonly ICacheProvider _cacheProvider;
        private readonly IBvnProcessor _bvnProcessor;
        private readonly IPostBridgeProcessor _postBridgeProvider;
        private readonly SystemSettings _settings;

        public UserService(
                    IMessageProvider messageProvider, IValidators validators, ILogger<UserService> logger,
                   IUserDAO userDAO, ICryptoProvider cryptoProvider, IPostBridgeProcessor postBridgeProcessor,
                    IOtpService otpService, ISecretQuestionDAO secretQuestionDAO, IDeviceDAO deviceDAO,
                    IReleasedDeviceDAO releasedDeviceDAO, ICacheOptionsProvider cacheOptionsProvider, ICacheProvider cacheProvider, IBvnProcessor bvnProcessor,
                    IOptions<SystemSettings> settings) : base(secretQuestionDAO, messageProvider, logger, cryptoProvider)
        {
            _userDAO = userDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _validators = validators;
            _logger = logger;
            _otpService = otpService;
            _secretQuestionDAO = secretQuestionDAO;
            _deviceDAO = deviceDAO;
            _releasedDeviceDAO = releasedDeviceDAO;
            _cacheOptionsProvider = cacheOptionsProvider;
            _cacheProvider = cacheProvider;
            _bvnProcessor = bvnProcessor;
            _postBridgeProvider = postBridgeProcessor;
            _settings = settings.Value;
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
                        _messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT));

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
            //Intention
            //var device = await _deviceDAO.Find(request.DeviceId);
            //if (device?.User == null || device.UserId != user.Id)
            //{
            //    return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
            //                     ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            //}


            var question = await GetSecretQuestion(user.Id);

            var result = new InitiatePasswordResetResponseDTO
            {
                PhoneNumber = user.PhoneNumber,
                Question = new QuestionDTO()
                {
                    QuestionReference = question.QuestionReference,
                    Question = question.Question,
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

            //Intentional
            //var device = await _deviceDAO.Find(request.DeviceId);
            //if (device?.User == null || device.UserId != user.Id)
            //{
            //    return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.UNAUTHORIZED,
            //                     ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            //}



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
            user.ResetFailedLoginCount();

            await _userDAO.Update(user);

            response.IsSuccessful = true;

            return response;
        }

        public async Task<PayloadResponse<InitiatePinResetResponseDTO>> InitiatePinResetAsync(long userId)
        {

            var response = new PayloadResponse<InitiatePinResetResponseDTO>();

            var user = await _userDAO.Find(userId);

            var question = await GetSecretQuestion(user.Id);

            var initiatePinResetResponseDTO = new InitiatePinResetResponseDTO
            {
                Question = new QuestionDTO()
                {
                    QuestionReference = question.QuestionReference,
                    Question = question.Question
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

        public async Task<BasicResponse> CardSecreteQuestionResetAsync(CardSecretQuestionResetRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse(false);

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
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceActivationResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.USER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            }


            var validateCardResult = await _postBridgeProvider.ValidateCardAsync(
                                        user.AccountNumber, request.CardPanPrefix,
                                        request.CardPanSurfix, request.CardPin
                                        );
            if (!validateCardResult.IsSuccessful)
            {
                return ErrorResponse.Create<BasicResponse>(
                        validateCardResult.FaultType,
                        validateCardResult.Error.ErrorCode,
                        _messageProvider.GetMessage(validateCardResult.Error.ErrorCode));
            }

            await _otpService.SendOtpAsync(user.PhoneNumber, OtpPurpose.QUESTIONS_RESET);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> BvnSecreteQuestionResetAsync(BvnSecretQuestionResetRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };


            var isValidDob = DateTime.TryParse(request.DateOfBirth, out var dtDob);
            if (!isValidDob)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_INPUT_PARAMETER, _messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER));
            }

            var user = await _userDAO.FindByUsername(request.Username);
            if (user == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.USER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            }


            var bvnValidationResult = await GetBvnAsync(request.Bvn);

            if (!bvnValidationResult.IsSuccessful)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }

            var payload = bvnValidationResult.GetPayload();
            DateTime bvnDob = Convert.ToDateTime(payload.DateOfBirth);

            if (!dtDob.Equals(bvnDob))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }

            if (string.IsNullOrEmpty(payload.PhoneNumber))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.NO_PHONE_NUMBER_FOUND, _messageProvider.GetMessage(ResponseCodes.NO_PHONE_NUMBER_FOUND));
            }

            await _otpService.SendOtpAsync(payload.PhoneNumber, OtpPurpose.ONBOARDING);

            if (!bvnValidationResult.IsSuccessful)
            {
                return ErrorResponse.Create<BasicResponse>(
                        bvnValidationResult.FaultType,
                        bvnValidationResult.Error.ErrorCode,
                        _messageProvider.GetMessage(bvnValidationResult.Error.ErrorCode));
            }

            await _otpService.SendOtpAsync(user.PhoneNumber, OtpPurpose.QUESTIONS_RESET);

            response.IsSuccessful = true;
            return response;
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

            result = await _bvnProcessor.GetBvnDetailsAsync(bvn);

            if (result.IsSuccessful)
            {
                await _cacheProvider.Set(bvnKey, result.GetPayload(), cacheOptions); // store for a day
            }

            return result;
        }

        public async Task<BasicResponse> CompleteSecreteQuestionResetAsync(CompleteSecretQuestionResetRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse(false);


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
                return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
                               ResponseCodes.USER_NOT_FOUND, _messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND));
            }
            //var device = await _deviceDAO.Find(request.DeviceId);
            //if (device?.User == null)
            //{
            //    //If the device is not tied to any user it cant be used to change secrete question.
            //    return ErrorResponse.Create<PayloadResponse<InitiatePasswordResetResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
            //                     ResponseCodes.DEVICE_MISMATCH, _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            //}


            var validationResponse = await _otpService.ValidateOtpAsync(user.PhoneNumber, request.OTP, OtpPurpose.QUESTIONS_RESET);
            if (!validationResponse.IsSuccessful)
            {
                return validationResponse;
            };

            var ticket = _secretQuestionDAO.Begin();

            try
            {
                await _secretQuestionDAO.Delete(user.Id);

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
            }
            catch (Exception e)
            {
                _logger.LogError("Error resetting secret questions: {0}", e);
                ticket.Rollback();
                return ErrorResponse.Create<BasicResponse>(FaultMode.SERVER,
                        ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<GetDevicesResponseDTO>>> GetDevicesAsync(long userId, string deviceId)
        {
            var response = new PayloadResponse<IEnumerable<GetDevicesResponseDTO>>(false);

            var devices = await _deviceDAO.FindByUserId(userId);

            List<GetDevicesResponseDTO> getDevicesResponseDTO = new List<GetDevicesResponseDTO>();
            var deviceResponse = new GetDevicesResponseDTO();

            foreach (var device in devices)
            {
                deviceResponse.DeviceModel = device.Model;
                deviceResponse.DeviceId = device.DeviceId;
                deviceResponse.IsCurrentlyLoggedIn = device.DeviceId == deviceId ? true : false;

                getDevicesResponseDTO.Add(deviceResponse);
            }

            response.IsSuccessful = true;
            response.SetPayload(getDevicesResponseDTO);
            return response;
        }

        public async Task<PayloadResponse<InitiateDeviceActivationResponseDTO>> InitiateDeviceActivationAsync(InitiateDeviceActivationRequestDTO request)
        {
            var response = new PayloadResponse<InitiateDeviceActivationResponseDTO>(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceActivationResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.FindByUsername(request.UserName);
            if (user == null)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceActivationResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.USER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            }

            var deviceActivationValidation = await ValidateDevice(request.DeviceId, user.Id);

            if (!deviceActivationValidation.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceActivationResponseDTO>>(
                        deviceActivationValidation.FaultType, deviceActivationValidation.Error.ErrorCode, deviceActivationValidation.Error.Description);
            }

            var question = await GetSecretQuestion(user.Id);

            var initiateActivateDeviceResponseDTO = new InitiateDeviceActivationResponseDTO
            {
                QuestionReference = question.QuestionReference,
                Question = question.Question
            };

            await _otpService.SendOtpAsync(user.PhoneNumber, OtpPurpose.ADD_DEVICE);

            response.SetPayload(initiateActivateDeviceResponseDTO);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> CompleteDeviceActivationAsync(CompleteDeviceActivationRequestDTO request)
        {
            var response = new BasicResponse(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.FindByUsername(request.UserName);
            if (user == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.USER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            }

            var deviceActivationValidation = await ValidateDevice(request.DeviceId, user.Id);

            if (!deviceActivationValidation.IsSuccessful)
            {
                return ErrorResponse.Create<BasicResponse>(
                        deviceActivationValidation.FaultType, deviceActivationValidation.Error.ErrorCode, deviceActivationValidation.Error.Description);
            }

            var validateOTPResponse = await _otpService.ValidateOtpAsync(user.PhoneNumber, request.OTP, OtpPurpose.ADD_DEVICE);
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
                DeviceId = request.DeviceId,
                UserId = user.Id,
                Model = request.DeviceModel
            };

            await _deviceDAO.Add(device);

            response.IsSuccessful = true;
            return response;
        }

        private async Task<BasicResponse> ValidateDevice(string deviceId, long userId)
        {
            var response = new BasicResponse(false);

            var device = await _deviceDAO.Find(deviceId);
            if (device?.UserId == userId)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE,
                ResponseCodes.USER_DEVICE_ALREADY, _messageProvider.GetMessage(ResponseCodes.USER_DEVICE_ALREADY));
            }

            var numberOfDeviceAdded = await _deviceDAO.CountAssignedDevices(userId);
            if (numberOfDeviceAdded! < _settings.DeviceCount)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.LIMIT_EXCEEDED,
                ResponseCodes.DEVICE_LIMIT_REACHED, _messageProvider.GetMessage(ResponseCodes.DEVICE_LIMIT_REACHED));
            }

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<InitiateDeviceReleaseResponseDTO>> InitiateDeviceReleaseAsync(InitiateDeviceReleaseRequestDTO request, AuthenticatedUserDTO user)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<InitiateDeviceReleaseResponseDTO>(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceReleaseResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            if (request.DeviceId == user.DeviceId)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceReleaseResponseDTO>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.CANNOT_REMOVE_LOGGED_IN_DEVICE,
                        _messageProvider.GetMessage(ResponseCodes.CANNOT_REMOVE_LOGGED_IN_DEVICE));
            }

            var device = await _deviceDAO.Find(request.DeviceId);
            if (device == null)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceReleaseResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.DEVICE_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.DEVICE_NOT_FOUND));
            }
            if (device.UserId != user.UserId)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceReleaseResponseDTO>>(
                        FaultMode.INVALID_OBJECT_STATE, ResponseCodes.DEVICE_MISMATCH,
                        _messageProvider.GetMessage(ResponseCodes.DEVICE_MISMATCH));
            }

            var releaseDevice = new ReleasedDevice
            {
                UserId = device.UserId,
                Model = device.Model,
                DeviceId = device.DeviceId,
                ReleaseStatus = ReleaseStatus.Started.ToString(),
                ReleaseReference = Guid.NewGuid().ToString(),

            };
            await _releasedDeviceDAO.Add(releaseDevice);

            var question = await GetSecretQuestion(user.UserId);
            var initiateDeviceReleaseResponseDTO = new InitiateDeviceReleaseResponseDTO
            {
                QuestionReference = question.QuestionReference,
                Question = question.Question,
                ReleaseReference = releaseDevice.ReleaseReference
            };

            response.SetPayload(initiateDeviceReleaseResponseDTO);
            response.IsSuccessful = true;

            return response;
        }
        public async Task<BasicResponse> CompleteDeviceReleaseAsync(CompleteDeviceReleaseRequestDTO request, AuthenticatedUserDTO user)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var releaseDevice = await _releasedDeviceDAO.Find(request.ReleaseReference);
            if (releaseDevice == null || releaseDevice.DeviceId != request.DeviceId)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateDeviceReleaseResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.REQUEST_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
            }

            var validateAnswerResponse = await ValidateAnswer(request.Answer);
            if (!validateAnswerResponse.IsSuccessful)
            {
                return validateAnswerResponse;
            }

            releaseDevice.ReleaseStatus = ReleaseStatus.Completed.ToString();
            releaseDevice.DateReleased = DateTime.Now;

            var ticket = _deviceDAO.Begin();
            _releasedDeviceDAO.Join(ticket);

            await _deviceDAO.Delete(request.DeviceId);
            await _releasedDeviceDAO.Update(releaseDevice);

            ticket.Commit();

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<QuestionDTO>> GetSecretQuestionAsync(long userId)
        {
            var response = new PayloadResponse<QuestionDTO>(false);
            var question = await GetSecretQuestion(userId);
            response.SetPayload(question);
            response.IsSuccessful = true;
            return response;
        }
    }
}
