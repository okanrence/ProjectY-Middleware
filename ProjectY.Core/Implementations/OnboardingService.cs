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
        public async Task<BasicResponse> CompleteOnboarding(CompleteOnboardingRequestDTO request)
        {
            var response = new BasicResponse();
            if (request.RequestBodyIsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var customerExist = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customerExist != null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.CUSTOMER_ALREADY_EXIST,
                        $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_EXIST)}");
            };

            var pendingCustomer = await _onboardingDAO.FindByPhoneNumber(request.PhoneNumber);
            if (pendingCustomer == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.CUSTOMER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_NOT_FOUND)}");
            };

            var validOTP = await _otpService.ValidateOtp(request.PhoneNumber, request.OTP, OtpPurpose.ONBOARDING);

            if (validOTP.IsSuccessful == false)
            {
                FaultMode otpFault = validOTP.FaultType;
                string errorCode = validOTP.Error.ResponseCode;

                return ErrorResponse.Create<BasicResponse>(
                        otpFault,
                        errorCode,
                        $"{_messageProvider.GetMessage(validOTP.Error.ResponseDescription)}");
            };

            var activateCustomer = await _omniChannelProvider.ActivateProfile(request.PhoneNumber,
                                            request.Pin, request.Password, request.SecretQuestions);
            if (activateCustomer.IsSuccessful == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.SERVER,
                        ResponseCodes.SERVER_ERROR,
                        $"{ResponseCodes.SERVER_ERROR}");
            };

            var customer = new Customer
            {
                PhoneNumber = request.PhoneNumber,
                BVN = request.BVN,
                FirstName = pendingCustomer.FirstName,
                LastName = pendingCustomer.LastName,
                MiddleName = pendingCustomer.MiddleName,
                EmailAddress = request.EmailAddress,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                Title = request.Title,
                DateCreated = DateTime.Now
            };

            var createdCustomerId = await _customerDAO.Add(customer);
            if (createdCustomerId <= 0)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.SERVER,
                        ResponseCodes.CUSTOMER_CREATION_FAILED,
                        $"{ResponseCodes.CUSTOMER_CREATION_FAILED}");
            };

            // This will be used to update the customer onboarding status to be completed in the onboarding table...
            pendingCustomer = new Onboarding {
                PhoneNumber = request.PhoneNumber,
                OnboardingStatus = OnboardingStatus.Completed
            };

            await _onboardingDAO.Update(pendingCustomer);
            response.IsSuccessful = true;
            return response;
        }


        public async Task<PayloadResponse<string>> InitiateOnboarding(InitiateOnboardingDTO request)
        {
            var response = new PayloadResponse<string>(false);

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
                    Reference = Guid.NewGuid().ToString()
                };

                 await _onboardingDAO.Add(onboarding);
                response.IsSuccessful = true;
                response.SetPayload(onboarding.Reference); //this should actually be a guid. it's bad practice to return a db id to an external party. to be dealt with later
                return response;
            }
            else
            {
                if (existingOnboarding.OnboardingStatus == OnboardingStatus.Started)
                {
                    var customerExists = await _customerDAO.FindByPhoneNumber(request.PhoneNumber) != null;

                    if (customerExists)
                    {
                        existingOnboarding.OnboardingStatus = OnboardingStatus.Completed;
                        await _onboardingDAO.Update(existingOnboarding);

                        return ErrorResponse.Create<PayloadResponse<string>>(
                      FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CUSTOMER_ALREADY_EXIST, _messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_EXIST));
                    }
                    else
                    {
                        var message = await _otpService.CreateOtpMessage(request.PhoneNumber, OtpPurpose.ONBOARDING);
                        //Send SMS message here. Interface not ready yet

                        response.IsSuccessful = true;
                        response.SetPayload(existingOnboarding.Reference);
                        return response;
                    }
                }
                else
                {
                    return ErrorResponse.Create<PayloadResponse<string>>(
                      FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CUSTOMER_ALREADY_EXIST, _messageProvider.GetMessage(ResponseCodes.CUSTOMER_ALREADY_EXIST));
                }
            }
        }

        public async Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, string dateOfBirth)
        {
            var result = await _bvnServiceProvider.ValidateBVN(bvn);
            var response = new PayloadResponse<BvnDetailsDTO>(false);
            if (result?.Result == null)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN) );
            }
            DateTime dob = Convert.ToDateTime(dateOfBirth);
            DateTime bvnDob = Convert.ToDateTime(result.Result.DateOfBirth);
            if (!dob.Equals(bvnDob))
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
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