using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class OnboardingService : IOnboardingService
    {
        private readonly IMessageProvider _messageProvider;
        private readonly IOnboardingDAO _onboardingDAO;
        private readonly ICustomerDAO _customerDAO;
        private readonly IOmniChannelProvider _omniChannelProvider;
        private readonly IOtpService _otpService;
        public OnboardingService(IMessageProvider messageProvider, IOnboardingDAO onboardingDAO,
                                IOtpService otpService, IOmniChannelProvider omniChannelProvider, ICustomerDAO customerDAO)
        {
            _messageProvider = messageProvider;
            _onboardingDAO = onboardingDAO;
            _otpService = otpService;
            _omniChannelProvider = omniChannelProvider;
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

            var pendingCustomer = await _onboardingDAO.GetFromOnboardingTable(request.PhoneNumber);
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
            return response;
        }

        public Task InitiateOnboarding(InitiateOnboardingDTO request)
        {
            //TODO : Validations
            //check if phone already exists in RegistrationDAO
            //Call reserve profile
            //Send OTP
            //Insert into registration table
            //return response


            throw new NotImplementedException();
        }

        public Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, DateTime dateOfBirth)
        {
            throw new NotImplementedException();
        }
    }
}
