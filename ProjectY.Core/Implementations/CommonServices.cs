using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Core.Implementations
{
    public abstract class CommonServices
    {
        private readonly ILogger<CommonServices> _logger;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        IMessageProvider _messageProvider;

        public CommonServices(ISecretQuestionDAO secretQuestionDAO, IMessageProvider messageProvider, 
                ILogger<CommonServices> logger, ICryptoProvider cryptoProvider
            )
        {
            _secretQuestionDAO = secretQuestionDAO;
            _messageProvider = messageProvider;
            _logger = logger;
            _cryptoProvider = cryptoProvider;
        }

        public async Task<BasicResponse> ValidateAnswer(AnswerDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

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

        public async Task<BasicResponse> ValidatePin(string Pin, string userPin, string userPinSalt)
        {
            _logger.LogInformation($"{Pin}=>{userPin}=>{userPinSalt}");
            var response = new BasicResponse(false);
            var verifyPin = await _cryptoProvider.AreEqualAsync(Pin, userPin, userPinSalt);
            if (!verifyPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));
            }

            response.IsSuccessful = true;
            return response;
        }

        public async Task<QuestionDTO> GetSecretQuestion(long userId)
        {
            var questions = (await _secretQuestionDAO.FindByUserId(userId)).ToArray();

            var questionIndex = (new Random().Next(1, questions.Length)) - 1;

            var questionDTO = new QuestionDTO
            {
                QuestionReference = questions[questionIndex].QuestionReference,
                Question = questions[questionIndex].Question

            };

            return questionDTO;
        }
    }
}
