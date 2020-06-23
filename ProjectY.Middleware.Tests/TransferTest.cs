using FluentAssertions;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ProjectY.Middleware.Tests
{
    public class GetAccountNameTest
    {
        readonly ITransferService _sut;
        readonly Startup _testStartup;
        public GetAccountNameTest()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.TransferService;
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            var response = await _sut.GetAccountNameAsync("", "002Bank");
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenAccountNumberIsWrong_ShouldFail()
        {
            var response = await _sut.GetAccountNameAsync("10000000002", "002Bank");
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().NotBeEquivalentTo("FI00");
        }

        [Fact]
        public async Task WhenAccountNumberIsCorrect_ShouldSucceed()
        {
            var response = await _sut.GetAccountNameAsync("0016543872", "002Bank");
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();
        }
    }


    public class SelfTransferTest
    {
        readonly ITransferService _sut;
        readonly Startup _testStartup;
        readonly long _userWithPinId;

        private static TransferRequestDTO _selfTransfer;

        public SelfTransferTest()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.TransferService;
            _selfTransfer = RequestData.selfTransfer();
            _userWithPinId = _testStartup.UserDAO.FindByUsername("Maintester1").Result.Id;
        
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _selfTransfer.SourceAccountId = "";
            var response = await _sut.SelfTransferAsync(_selfTransfer, _userWithPinId);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenSourceAndDestinationAccountMatch_ShouldFail()
        {
            _selfTransfer.DestinationAccountId = "01232091827";
            var response = await _sut.SelfTransferAsync(_selfTransfer, _userWithPinId);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenNarrationContainSpecialCharacter_ShouldFail()
        {
            _selfTransfer.Narration = "has special char test .";
            var response = await _sut.SelfTransferAsync(_selfTransfer, _userWithPinId);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task SelfTransfer_ShouldSucceed()
        {
            var response = await _sut.SelfTransferAsync(_selfTransfer,_userWithPinId);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();
        }
    }

    public class IntrabankTransferTest
    {
        readonly ITransferService _sut;
        readonly Startup _testStartup;
        readonly long _userWithPinId;
        private static AuthenticatedTransferRequest _intrabankTransfer;
        public IntrabankTransferTest()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.TransferService;
            _intrabankTransfer = RequestData.intrabankTransfer();
            _userWithPinId = _testStartup.UserDAO.FindByUsername("Maintester1").Result.Id;
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _intrabankTransfer.SourceAccountId = "";
            var response = await _sut.TransferAsync(_intrabankTransfer, _userWithPinId);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenPinIsWrong_ShouldFail()
        {
            _intrabankTransfer.Pin = "134256";
            var response = await _sut.TransferAsync(_intrabankTransfer, _userWithPinId);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INCORRECT_TRANSACTION_PIN);
        }

        [Fact]
        public async Task IntrabankTransfer_ShouldSucceed()
        {
            var response = await _sut.TransferAsync(_intrabankTransfer, _userWithPinId);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();
        }
    }
}
