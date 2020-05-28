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
   public class InitiateOnboardingTests
    {
        readonly IOnboardingService _sut;
        readonly Startup _testStartup;
        private static InitiateOnboardingRequestDTO _initiateOnboardingRequest;
        public InitiateOnboardingTests()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.OnboardingService;
            _initiateOnboardingRequest = RequestData.initiateOnboarding();
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _initiateOnboardingRequest.PhoneNumber = string.Empty;
            var response = await _sut.InitiateOnboarding(_initiateOnboardingRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task AddNewUser_ShouldSucceed()
        {
            var response = await _sut.InitiateOnboarding(_initiateOnboardingRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();      
        }

        [Fact]
        public async Task WhenUserNameIsAlreadyTaken_ShouldFail()
        {
            _initiateOnboardingRequest.Username = "tester1";
            var response = await _sut.InitiateOnboarding(_initiateOnboardingRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.USERNAME_ALREADY_TAKEN);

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

        //[Fact]
        //public async Task WhenRequestObjectIsInvalid_ShouldFail()
        //{
        //   // _completeOnboardingRequest.PhoneNumber = string.Empty;
        //    var response = await _sut.CompleteOnboarding(_completeOnboardingRequest);
        //    response.Should().NotBeNull();
        //    response.IsSuccessful.Should().BeFalse();
        //    response.Error.ErrorCode.Should().NotBeNullOrEmpty()
        //        .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        //}

        //[Fact]
        //public async Task WhenDateOfBirthIsNOtValid_ShouldFail()
        //{
        //    _completeOnboardingRequest.DateOfBirth = Convert.ToDateTime("2020-04-18");
        //    var response = await _sut.CompleteOnboarding(_completeOnboardingRequest);
        //    response.Should().NotBeNull();
        //    response.IsSuccessful.Should().BeFalse();
        //    response.Error.ErrorCode.Should().NotBeNullOrEmpty()
        //        .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_DOB);
        //}

        //[Fact]
        //public async Task WhenPasswordFormatIsNOtValid_ShouldFail()
        //{
        //    _completeOnboardingRequest.NewPassword.Password = "test";
        //    _completeOnboardingRequest.NewPassword.ConfirmPassword = "test";
        //    var response = await _sut.CompleteOnboarding(_completeOnboardingRequest);
        //    response.Should().NotBeNull();
        //    response.IsSuccessful.Should().BeFalse();
        //    response.Error.ErrorCode.Should().NotBeNullOrEmpty()
        //        .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_PASSWORD_FORMAT);
        //}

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
