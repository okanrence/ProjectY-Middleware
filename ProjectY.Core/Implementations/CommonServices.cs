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

        public async Task<QuestionDTO> GetSecretQuestion(long userId)
        {
            var questions = await _secretQuestionDAO.FindByCustomerId(userId);
            var questionsList = questions.ToList();

            Random random = new Random();
            var questionIndex = (random.Next(1, questionsList.Count)) - 1;

            var questionDTO = new QuestionDTO
            {
                QuestionReference = questionsList[questionIndex].QuestionReference,
                Question = questionsList[questionIndex].Question

            };

            return questionDTO;
        }
    }
}
