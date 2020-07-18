using FluentAssertions;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.OtpProvider;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using ProjectY.Middleware.Core;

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
            var response = await _sut.SendOtpAsync(_initiateOnboardingRequestWithAccount.PhoneNumber, OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
        }
    }

    public class ValidateOtpTest
    {
        readonly IOtpService _sut;
        readonly Startup _testStartup;
        private static InitiateOnboardingRequestDTO _initiateOnboardingRequestWithAccount;

        private static Otp _expiredOtp;
        private readonly IOtpDAO _otpDAO;
        public ValidateOtpTest()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.OtpService;
            _initiateOnboardingRequestWithAccount = RequestData.initiateOnboardingWithAccount();

            _expiredOtp = RequestData.expiredOtp();
            _otpDAO = _testStartup.OtpDAO;
        }

        [Fact]
        public async Task WhenPhoneNumberIsNotCorrect_ShouldFail()
        {
            var response = await 
                _sut.ValidateOtpAsync("01232123123", "000000", OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_OTP);
        }

        [Fact]
        public async Task WhenOtpHasExpired_ShouldFail()
        {
            await _otpDAO.Add(_expiredOtp);
            var response = await
                _sut.ValidateOtpAsync(_expiredOtp.PhoneNumber, "123456", OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.EXPIRED_OTP);
        }

        [Fact]
        public async Task WhenOtpIsNotCorrect_ShouldFail()
        {
            await _sut.SendOtpAsync(_initiateOnboardingRequestWithAccount.PhoneNumber, OtpPurpose.ONBOARDING);
            var response = await
                _sut.ValidateOtpAsync(
                    _initiateOnboardingRequestWithAccount.PhoneNumber,
                    "000000", OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_OTP);
        }

        [Fact]
        public async Task WhenOTPIsValid_ShouldSucceed()
        {
            await _sut.SendOtpAsync(_initiateOnboardingRequestWithAccount.PhoneNumber, OtpPurpose.ONBOARDING);
            var response = await
                _sut.ValidateOtpAsync(
                    _initiateOnboardingRequestWithAccount.PhoneNumber,
                    "123456", OtpPurpose.ONBOARDING);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();
        }
    }
}
