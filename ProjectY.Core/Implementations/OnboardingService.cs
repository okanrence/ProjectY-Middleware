using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Core.DAO;
using ProjectY.Core.Models;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using Services_BVN;

namespace ProjectY.Middleware.Core.Implementations
{
    public class OnboardingService : IOnboardingService
    {
        private readonly IBVNServiceProvider _bvnServiceProvider;
        private readonly IOnboardingDAO _onboardingDAO;
        private readonly ICustomerDAO _customerDAO;
        private readonly IOmniChannelProvider _omniChannelProvider;
        private readonly IOtpService _otpService;
        private readonly IMessageProvider _messageProvider;

        public OnboardingService(
            IBVNServiceProvider bvnServiceProvider, IOnboardingDAO onboardingDAO,
            IOmniChannelProvider omniChannelProvider, IOtpService otpService,
            IMessageProvider messageProvider, ICustomerDAO customerDAO)
        {
            _otpService = otpService;
            _messageProvider = messageProvider;
            _omniChannelProvider = omniChannelProvider;
            _onboardingDAO = onboardingDAO;
            _bvnServiceProvider = bvnServiceProvider;
            _customerDAO = customerDAO;

        }
        public Task CompleteOnboarding(CompleteOnboardingDTO request)
        {
            throw new NotImplementedException();
        }

        public async Task<PayloadResponse<long>> InitiateOnboarding(InitiateOnboardingDTO request)
        {
            var response = new PayloadResponse<long>(false);

            Onboarding existingOnboarding = await _onboardingDAO.FindByPhoneNumber(request.PhoneNumber);
            if (existingOnboarding == null)
            {

                await _omniChannelProvider.ReserveProfile(request.PhoneNumber, request.FirstName, request.LastName, request.MiddleName); //OmniChannel might be removed

                var message = await _otpService.CreateOtpMessage(request.PhoneNumber, OtpPurpose.ONBOARDING);
                //Send SMS message here

                var onboarding = new Onboarding
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    MiddleName = request.MiddleName,
                    PhoneNumber = request.PhoneNumber,
                };

                long onboardingId = await _onboardingDAO.Add(onboarding);
                response.IsSuccessful = true;
                response.SetPayload(onboardingId); //this should actually be a guid. it's bad practice to return a db id to an external party. to be dealt with later
                return response;
            }
            else
            {
                if (existingOnboarding.OnboardingStatus == OnboardingStatus.Started)
                {
                    var customerExists = await _customerDAO.GetByPhoneNumber(request.PhoneNumber) != null;

                    if (customerExists)
                    {
                        existingOnboarding.OnboardingStatus = OnboardingStatus.Completed;
                        await _onboardingDAO.Update(existingOnboarding);

                        return ErrorResponse.Create<PayloadResponse<long>>(
                      FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CUSTOMER_ALREADY_ONBOARDED, _messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_ONBOARDED));
                    }
                    else
                    {
                        var message = await _otpService.CreateOtpMessage(request.PhoneNumber, OtpPurpose.ONBOARDING);
                        //Send SMS message here. Interface not ready yet

                        response.IsSuccessful = true;
                        response.SetPayload(existingOnboarding.Id);
                        return response;
                    }
                }
                else
                {
                    return ErrorResponse.Create<PayloadResponse<long>>(
                      FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CUSTOMER_ALREADY_ONBOARDED, _messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_ONBOARDED));
                }
            }
        }

        public async Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, string dateOfBirth)
        {
            var result = await _bvnServiceProvider.ValidateBVN(bvn);
            var response = new PayloadResponse<BvnDetailsDTO>(false);
            if (result?.Result == null)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(
                    FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INPUT_VALIDATION_FAILURE, "BVN validation failure"
                );
            }
            DateTime dob = Convert.ToDateTime(dateOfBirth);
            DateTime bvnDob = Convert.ToDateTime(result.Result.DateOfBirth);
            if (!dob.Equals(bvnDob))
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(
                    FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INPUT_VALIDATION_FAILURE, "DateOfBirth does not match");
            }
            BvnDetailsDTO bvnDetails = new BvnDetailsDTO
            {
                FirstName = result.Result.FirstName,
                LastName = result.Result.LastName,
                MiddleName = result.Result.MiddleName,
                PhoneNumber = result.Result.PhoneNumber1,
                Email = result.Result.Email,
                DateOfBirth = Convert.ToDateTime(result.Result.DateOfBirth),
                Gender = result.Result.Gender,
                Title = result.Result.Title
            };
            response.IsSuccessful = true;
            response.SetPayload(bvnDetails);
            return response;
        }
    }
}