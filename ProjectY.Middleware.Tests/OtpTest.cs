using FluentAssertions;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.OtpProvider;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;


namespace ProjectY.Middleware.Tests
{
    public class SendOtpTest
    {
        readonly IOtpService _sut;
        readonly Startup _testStartup;
        private static InitiateOnboardingRequestDTO _initiateOnboardingRequestWithAccount;
        public SendOtpTest()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.OtpService;
            _initiateOnboardingRequestWithAccount = RequestData.initiateOnboardingWithAccount();
        }

        [Fact]
        public async Task ShouldSendOTP()
        {
            var response = await _sut.SendOtp(_initiateOnboardingRequestWithAccount.PhoneNumber, OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
        }
    }

    public class ValidateOtpTest
    {
        readonly IOtpService _sut;
        readonly Startup _testStartup;
        private static InitiateOnboardingRequestDTO _initiateOnboardingRequestWithAccount;
        public ValidateOtpTest()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.OtpService;
            _initiateOnboardingRequestWithAccount = RequestData.initiateOnboardingWithAccount();
        }

        [Fact]
        public async Task WhenUserHasNoOtp_ShouldFail()
        {
            _initiateOnboardingRequestWithAccount.PhoneNumber = string.Empty;
            var response = await 
                _sut.ValidateOtp(
                    _initiateOnboardingRequestWithAccount.PhoneNumber,
                    "000000", OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_OTP);
        }

        [Fact(Skip ="Incomplete")]
        public async Task WhenOtpHasExpired_ShouldFail()
        {
            var response = await
                _sut.ValidateOtp(
                    _initiateOnboardingRequestWithAccount.PhoneNumber,
                    "955813", OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.EXPIRED_OTP);
        }

        [Fact]
        public async Task WhenOtpIsNotCorrect_ShouldFail()
        {
            var response = await
                _sut.ValidateOtp(
                    _initiateOnboardingRequestWithAccount.PhoneNumber,
                    "000000", OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_OTP);
        }
    }
}
