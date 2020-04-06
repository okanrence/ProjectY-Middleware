using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerDAO _customerDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IMessageProvider _messageProvider;
        private readonly IValidators _validators;

        public CustomerService(
                    IMessageProvider messageProvider, IValidators validators, 
                    ICustomerDAO customerDAO, ICryptoProvider cryptoProvider)
        {
            _customerDAO = customerDAO;
            _cryptoProvider = cryptoProvider;
            _messageProvider = messageProvider;
            _validators = validators;
        }

        public async Task<BasicResponse> AddPin(string phoneNumber, CreatePinDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isValidPin = await _validators.IsValidPin(request.Pin);
            if (!isValidPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       _messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT));

            }

            var customer = await _customerDAO.FindByPhoneNumber(request.PhoneNumber);
            if (customer == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.CUSTOMER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_NOT_FOUND)}");
            };

            var pinSalt = await _cryptoProvider.GenerateSalt();
            var pin = await _cryptoProvider.GenerateHash(request.Pin, pinSalt);

            customer.Pin = pin;
            customer.PinSalt = pinSalt;

            await _customerDAO.Update(customer);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> GetPinStatus(string PhoneNumber)
        {
            var response = new BasicResponse();

            if (String.IsNullOrEmpty(PhoneNumber))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        "Phone Number is required.");
            };

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);
            if (customer == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.CUSTOMER_NOT_FOUND,
                        $"{_messageProvider.GetMessage(ResponseCodes.CUSTOMER_NOT_FOUND)}");
            };
            if (customer.Pin == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.NO_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.NO_PIN)}");
            };

            response.IsSuccessful = true;
            return response;
        }
    }
}
