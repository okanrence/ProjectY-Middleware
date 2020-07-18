using FluentAssertions;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ProjectY.Middleware.Tests
{
    public class AddPinTests
    {
        readonly IUserService _sut;
        readonly Startup _testStartup;
        private static CreatePinDTO _newPin;
        readonly long _userWithNoPinId;
        public AddPinTests()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.UserService;
            _newPin = RequestData.addPinRequest();
            _userWithNoPinId = _testStartup.UserDAO.FindByUsername("Maintester2").Result.Id;
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _newPin.NewPin.Pin = string.Empty;
            var response = await _sut.AddPinAsync(_userWithNoPinId, _newPin);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenPinFormatIsInvalid_ShouldFail()
        {
            _newPin.NewPin.Pin = "11122A";
            _newPin.NewPin.ConfirmPin = "11122A";
            var response = await _sut.AddPinAsync(_userWithNoPinId, _newPin);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_PIN_FORMAT);

        }

        [Fact]
        public async Task AddNewPin_ShouldSucceed()
        {
            var response = await _sut.AddPinAsync(_userWithNoPinId, _newPin);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();

        }
    }

    public class ChangePinTests
    {
        readonly IUserService _sut;
        readonly Startup _testStartup;
        private static ChangePinDTO _changePin;
        readonly long _userWithPinId;
        public ChangePinTests()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.UserService;
            _changePin = RequestData.changePinRequest();
            _userWithPinId = _testStartup.UserDAO.FindByUsername("Maintester1").Result.Id;
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _changePin.NewPin.Pin = string.Empty;
            var response = await _sut.ChangePinAsync(_userWithPinId, _changePin);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenPinFormatIsInvalid_ShouldFail()
        {
            _changePin.NewPin.Pin = "11122A";
            _changePin.NewPin.ConfirmPin = "11122A";
            var response = await _sut.ChangePinAsync(_userWithPinId, _changePin);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_PIN_FORMAT);

        }

        [Fact]
        public async Task WhenOldPinIsWrong_ShouldFail()
        {
            _changePin.OldPin = "11122A";
            var response = await _sut.ChangePinAsync(_userWithPinId, _changePin);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_OLD_PIN);

        }

        [Fact]
        public async Task WhenOldAndNewPinMatch_ShouldFail()
        {
            _changePin.NewPin.Pin = "214365";
            _changePin.NewPin.ConfirmPin = "214365";
            var response = await _sut.ChangePinAsync(_userWithPinId, _changePin);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);

        }

        [Fact]
        public async Task ChangeOldPin_ShouldSucceed()
        {
            var response = await _sut.ChangePinAsync(_userWithPinId, _changePin);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();

        }
    }

    public class CompletePinReset
    {
        readonly IUserService _sut;
        readonly Startup _testStartup;
        private static CompletePinResetDTO _completePinReset;
        readonly long _userWithPinId;

        private readonly ICryptoProvider _cryptoProvider;
        private readonly ISecretQuestionDAO _secretQuestionDAO;
        public CompletePinReset()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.UserService;
            _completePinReset = RequestData.completePinResetRequest();
            _userWithPinId = _testStartup.UserDAO.FindByUsername("Maintester1").Result.Id;

            _cryptoProvider = _testStartup.CryptoProvider;
            _secretQuestionDAO = _testStartup.SecretQuestionDAO;
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _completePinReset.NewPin.Pin = string.Empty;
            var response = await _sut.CompletePinResetAsync(_userWithPinId, _completePinReset);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenPinFormatIsInvalid_ShouldFail()
        {
            _completePinReset.NewPin.Pin = "11122A";
            _completePinReset.NewPin.ConfirmPin = "11122A";
            var response = await _sut.CompletePinResetAsync(_userWithPinId, _completePinReset);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_PIN_FORMAT);

        }

        [Fact]
        public async Task WhenQuestionReferenceIsInvalid_ShouldFail()
        {
            _completePinReset.Answer.QuestionReference = "11122A";
            var response = await _sut.CompletePinResetAsync(_userWithPinId, _completePinReset);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.NO_QUESTIONS);
        }

        [Fact]
        public async Task WhenAnswerIsIncorrect_ShouldFail()
        {
            var question = (await _sut.InitiatePinResetAsync(_userWithPinId)).GetPayload();
            var secreteQuestion = await _secretQuestionDAO.FindByQuestionReference(question.Question.QuestionReference);
            var answer = await validateAnswer("John", "Team Leader", secreteQuestion);

            _completePinReset.Answer.Answer = "incorrect answer";
            _completePinReset.Answer.QuestionReference = question.Question.QuestionReference;


            var response = await _sut.CompletePinResetAsync(_userWithPinId, _completePinReset);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INCORRECT_ANSWER);
        }

        [Fact]
        public async Task ChangeOldPin_ShouldSucceed()
        {
            var question = (await _sut.InitiatePinResetAsync(_userWithPinId)).GetPayload();
            var secreteQuestion = await _secretQuestionDAO.FindByQuestionReference(question.Question.QuestionReference);
            var answer = await validateAnswer("John", "Team Leader", secreteQuestion);

            _completePinReset.Answer.Answer = answer;
            _completePinReset.Answer.QuestionReference = question.Question.QuestionReference;

            var response = await _sut.CompletePinResetAsync(_userWithPinId, _completePinReset);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();

        }

        public async Task<string> validateAnswer(string answer1, string answer2, SecretQuestion secretQuestion)
        {
            var answer = answer1;

            var verifySecretQuestion = await _cryptoProvider.AreEqualAsync(answer1.ToLower(),
                                                secretQuestion.Answer, secretQuestion.AnswerSalt);

            if (!verifySecretQuestion)
            {
                answer = answer2;
            }
            return answer.ToLower();
        }
    }

    public class ChangePasswordTests
    {
        readonly IUserService _sut;
        readonly Startup _testStartup;
        private static ChangePasswordDTO _changePassword;
        readonly long _userWithPinId;
        public ChangePasswordTests()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.UserService;
            _changePassword = RequestData.changePasswordRequest();
            _userWithPinId = _testStartup.UserDAO.FindByUsername("Maintester1").Result.Id;
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _changePassword.NewPassword.Password = string.Empty;
            var response = await _sut.ChangePasswordAsync(_userWithPinId, _changePassword);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenPasswordFormatIsInvalid_ShouldFail()
        {
            _changePassword.NewPassword.Password = "11122A";
            _changePassword.NewPassword.ConfirmPassword = "11122A";
            var response = await _sut.ChangePasswordAsync(_userWithPinId, _changePassword);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_PASSWORD_FORMAT);

        }

        [Fact]
        public async Task WhenOldPasswordIsWrong_ShouldFail()
        {
            _changePassword.OldPassword = "11122A";
            var response = await _sut.ChangePasswordAsync(_userWithPinId, _changePassword);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_OLD_PASSWORD);

        }

        [Fact]
        public async Task WhenOldAndNewPasswordMatch_ShouldFail()
        {
            _changePassword.NewPassword.Password = "Maintester1@123";
            _changePassword.NewPassword.ConfirmPassword = "Maintester1@123";
            var response = await _sut.ChangePasswordAsync(_userWithPinId, _changePassword);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.OLD_PASSWORD_MATCH);

        }

        [Fact]
        public async Task ChangeOldPassword_ShouldSucceed()
        {
            var response = await _sut.ChangePasswordAsync(_userWithPinId, _changePassword);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();

        }
    }
}
