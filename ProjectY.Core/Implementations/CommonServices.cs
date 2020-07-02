using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Utilities;

namespace ProjectY.Middleware.Core.Implementations
{
    public abstract class CommonServices
    {
        private readonly ILogger<CommonServices> _logger;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        private readonly IUserDAO _userDAO;
        private readonly IDeviceDAO _deviceDAO;
        private readonly SystemSettings _settings;
        IMessageProvider _messageProvider;

        public CommonServices(ISecretQuestionDAO secretQuestionDAO, IMessageProvider messageProvider, 
                ILogger<CommonServices> logger, ICryptoProvider cryptoProvider, IUserDAO userDAO, IDeviceDAO deviceDAO,
                IOptions<SystemSettings> settings
            )
        {
            _secretQuestionDAO = secretQuestionDAO;
            _messageProvider = messageProvider;
            _logger = logger;
            _cryptoProvider = cryptoProvider;
            _userDAO = userDAO;
            _deviceDAO = deviceDAO;
            _settings = settings.Value;
        }

        public async Task<BasicResponse> ValidateAnswer(AnswerDTO request)
        {
            var secretQuestion = await
                _secretQuestionDAO.FindByQuestionReference(request.QuestionReference);


            if (secretQuestion == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_QUESTIONS,
                       $"{_messageProvider.GetMessage(ResponseCodes.NO_QUESTIONS)}");
            }

            var verifySecretQuestion = await _cryptoProvider.AreEqualAsync(request.Answer.ToLower(),
                secretQuestion.Answer, secretQuestion.AnswerSalt);
            if (!verifySecretQuestion)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INCORRECT_ANSWER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INCORRECT_ANSWER)}");
            }

            return new BasicResponse(true);

        }

        public async Task<PayloadResponse<BaseActivateDeviceResponseDTO>> ActivateDeviceCommonValidation<U>(U request) where U : BaseActivateDeviceRequestDTO
        {
            var response = new PayloadResponse<BaseActivateDeviceResponseDTO>(false);
            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<BaseActivateDeviceResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.FindByUsername(request.UserName);
            if (user == null)
            {
                return ErrorResponse.Create<PayloadResponse<BaseActivateDeviceResponseDTO>>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.USER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.USER_NOT_FOUND)}");
            }

            var device = await _deviceDAO.Find(request.DeviceId);
            if (device?.User?.Username == request.UserName)
            {
                return ErrorResponse.Create<PayloadResponse<BaseActivateDeviceResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
                ResponseCodes.USER_DEVICE_ALREADY, _messageProvider.GetMessage(ResponseCodes.USER_DEVICE_ALREADY));
            }

            var numberOfDeviceAdded = await _deviceDAO.CountAssignedDevices(user.Id);
            if (numberOfDeviceAdded! < _settings.DeviceCount)
            {
                return ErrorResponse.Create<PayloadResponse<BaseActivateDeviceResponseDTO>>(FaultMode.LIMIT_EXCEEDED,
                ResponseCodes.DEVICE_LIMIT_REACHED, _messageProvider.GetMessage(ResponseCodes.DEVICE_LIMIT_REACHED));
            }

            var payload = new BaseActivateDeviceResponseDTO { user = user, device = device };
            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }
    }
}
