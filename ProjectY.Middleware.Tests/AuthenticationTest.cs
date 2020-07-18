using FluentAssertions;
using ProjectY.Middleware.Core;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Implementations;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ProjectY.Middleware.Tests
{
    public class LoginTest
    {
        readonly IAuthenticationService _sut;
        readonly Startup _testStartup;
        private static LoginRequestDTO _loginRequest;
        public LoginTest()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.AuthenticationService;
            _loginRequest = RequestData.LoginRequest();
        }

        [Fact]
        public async Task WhenRequestObjectIsInvalid_ShouldFail()
        {
            _loginRequest.Username = string.Empty;
            var response = await _sut.LoginAsync(_loginRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_INPUT_PARAMETER);
        }

        [Fact]
        public async Task WhenLoginDataIsInvalid_ShouldFail()
        {
            _loginRequest.Username = "testtime";
            var response = await _sut.LoginAsync(_loginRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.INVALID_LOGIN_DETAILS);
        }

        [Fact]
        public async Task WhenProfileIsLocked_ShouldFail()
        {
            _loginRequest.Username = "Maintester3";
            var response = await _sut.LoginAsync(_loginRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.ACCOUNT_LOCKED);
        }

        [Fact]
        public async Task WhenProfileIsDisable_ShouldFail()
        {
            _loginRequest.Username = "Maintester2";
            var response = await _sut.LoginAsync(_loginRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.ACCOUNT_DISABLED);
        }

        [Fact]
        public async Task ShouldLoginValidUser()
        {
            var response = await _sut.LoginAsync(_loginRequest);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();

        }
    }
}
