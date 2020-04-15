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
   public class OnboardingTests
    {
        readonly IOnboardingService _sut;
        readonly Startup _testStartup;
        public OnboardingTests()
        {
            _testStartup = Startup.Create();
            _sut = _testStartup.OnboardingService;
        }

        [Fact(Skip = "Broken")]
        public async Task HappyPath_ShouldSucceed()
        {
            var request = new InitiateOnboardingDTO()
            {
                FirstName = "Olanrewaju",
                LastName = "Okanrende",
                MiddleName = "O",
                PhoneNumber = "08029034598"
            };

            var response = await _sut.InitiateOnboarding(request);
            response.Should().NotBeNull();
            response.GetPayload().Should().NotBeNullOrEmpty();
            response.IsSuccessful.Should().BeTrue();
            response.Error.Should().BeNull();
           
        }

        [Fact]
        public async Task WhenPhoneIsAlreadyUsed_ShouldFail()
        {
            var request = new InitiateOnboardingDTO()
            {
                FirstName = "Olanrewaju",
                LastName = "Okanrende",
                MiddleName = "O",
                PhoneNumber = "08029034598"
            };

            var response = await _sut.InitiateOnboarding(request);
            response.Should().NotBeNull();
            response.IsSuccessful.Should().BeFalse();
            response.Error.ErrorCode.Should().NotBeNullOrEmpty()
                .And.Subject.Should().BeEquivalentTo(ResponseCodes.CUSTOMER_ALREADY_EXIST);

        }
    }
}
