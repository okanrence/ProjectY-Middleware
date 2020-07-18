using FluentAssertions;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization =true)]
namespace ProjectY.Middleware.Tests
{
   public class InitiateOnboardingTests
    {
        readonly IOnboardingService _sut;
        readonly Startup _testStartup;
        private static InitiateOnboardingRequestDTO _initiateOnboardingRequestWithAccount;
        private static InitiateOnboardingRequestDTO _initiateOnboardingRequestWithoutAccount;
        public InitiateOnboardingTests()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.OnboardingService;
            _initiateOnboardingRequestWithAccount = RequestData.initiateOnboardingWithAccount();
            _initiateOnboardingRequestWithoutAccount = RequestData.initiateOnboardingWithOutAccount();
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _initiateOnboardingRequestWithAccount.PhoneNumber = string.Empty;
            var response = await _sut.InitiateOnboardingAsync(_initiateOnboardingRequestWithAccount);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenBVNIsAlreadyTaken_ShouldFail()
        {
            _initiateOnboardingRequestWithoutAccount.Bvn = "22200000001";
            var response = await _sut.InitiateOnboardingAsync(_initiateOnboardingRequestWithoutAccount);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.BVN_ALREADY_REGISTERED);
        }


        [Fact]
        public async Task WhenUserNameIsAlreadyTaken_ShouldFail()
        {
            _initiateOnboardingRequestWithAccount.Username = "Maintester1";
            var response = await _sut.InitiateOnboardingAsync(_initiateOnboardingRequestWithAccount);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.USERNAME_ALREADY_TAKEN);
        }

        [Fact]
        public async Task WhenUserPasswordFormatIsInvalid_ShouldFail()
        {
            _initiateOnboardingRequestWithAccount.NewPassword.Password = "password";
            _initiateOnboardingRequestWithAccount.NewPassword.ConfirmPassword = "password";
            var response = await _sut.InitiateOnboardingAsync(_initiateOnboardingRequestWithAccount);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_PASSWORD_FORMAT);
        }

        [Fact]
        public async Task AddNewUserWithAccountNumber_ShouldSucceed()
        {
            var response = await _sut.InitiateOnboardingAsync(_initiateOnboardingRequestWithAccount);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();      
        }

        [Fact]
        public async Task AddNewUserWithoutAccountNumber_ShouldSucceed()
        {
            var response = await _sut.InitiateOnboardingAsync(_initiateOnboardingRequestWithoutAccount);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();
        }
    }

    public class CompleteOnboardingTest
    {
        readonly IOnboardingService _sut;
        readonly Startup _testStartup;
        private static CompleteOnboardingDTO _completeOnboardingRequest;
        public CompleteOnboardingTest()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.OnboardingService;
            _completeOnboardingRequest = RequestData.completeOnboarding();
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _completeOnboardingRequest.Username = string.Empty;
            var response = await _sut.CompleteOnboardingAsync(_completeOnboardingRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenUsernameIsNOtValid_ShouldFail()
        {
            _completeOnboardingRequest.Username = "teslim";
            var response = await _sut.CompleteOnboardingAsync(_completeOnboardingRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.USER_NOT_FOUND);
        }

        [Fact]
        public async Task AddNewDevice_ShouldSucceed()
        {
            var response = await _sut.CompleteOnboardingAsync(_completeOnboardingRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();
        }

        //[Fact]
        //public async Task WhenUserIsNotFoundFromOnboarding_ShouldFail()
        //{
        //  //  _completeOnboardingRequest.PhoneNumber = "08067212345";
        //    var response = await _sut.CompleteOnboarding(_completeOnboardingRequest);
        //    response.Should().NotBeNull();
        //    response.IsSuccessful.Should().BeFalse();
        //    response.Error.ErrorCode.Should().NotBeNullOrEmpty()
        //        .And.Subject.Should().BeEquivalentTo(ResponseCodes.USER_NOT_FOUND);
        //}

        //[Fact]
        //public async Task WhenOtpIsNotValid_ShouldFail()
        //{
        //    _completeOnboardingRequest.OTP = "000000";
        //    var response = await _sut.CompleteOnboarding(_completeOnboardingRequest);
        //    response.Should().NotBeNull();
        //    response.IsSuccessful.Should().BeFalse();
        //    response.Error.ErrorCode.Should().NotBeNullOrEmpty()
        //        .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_OTP);
        //}
    }
}
