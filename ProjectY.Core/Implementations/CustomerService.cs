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

            var customer = await _customerDAO.FindByPhoneNumber(phoneNumber);


            var pinSalt = await _cryptoProvider.GenerateSalt();
            var pin = await _cryptoProvider.GenerateHash(request.Pin, pinSalt);

            customer.Pin = pin;
            customer.PinSalt = pinSalt;

            await _customerDAO.Update(customer);
            response.IsSuccessful = true;

            return response;
        }

        public async Task<BasicResponse> ChangePassword(string PhoneNumber, ChangePasswordDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isNewPasswordValid = await _validators.IsValidPasword(request.NewPassword);
            var isOldPasswordValid = await _validators.IsValidPasword(request.OldPassword);
            if (!isNewPasswordValid || !isOldPasswordValid )
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PASSWORD_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD_FORMAT)}");

            }

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);

            var verifyOldPassword = await _cryptoProvider.AreEqual(request.OldPassword, customer.Password, customer.PasswordSalt);
            if (!verifyOldPassword)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PASSWORD,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PASSWORD)}");
            }

            var newPasswordSalt = await _cryptoProvider.GenerateSalt();
            var newPasswordHash = await _cryptoProvider.GenerateHash(request.NewPassword, newPasswordSalt);

            customer.Password = newPasswordHash;
            customer.PasswordSalt = newPasswordSalt;

            await _customerDAO.Update(customer);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> ChangePin(string PhoneNumber, ChangePinDTO request)
        {
            var response = new BasicResponse();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var isValidPin = await _validators.IsValidPin(request.NewPin);
            var isOldPinValid = await _validators.IsValidPin(request.OldPin);
            if (!isValidPin || isOldPinValid)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_PIN_FORMAT,
                       $"{_messageProvider.GetMessage(ResponseCodes.INVALID_PIN_FORMAT)}");

            }

            var customer = await _customerDAO.FindByPhoneNumber(PhoneNumber);
            if (customer.Pin == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.NO_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.NO_PIN)}");
            };

            var verifyOldPin = await _cryptoProvider.AreEqual(request.OldPin, customer.Pin, customer.PinSalt);
            if (!verifyOldPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_OLD_PIN,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_OLD_PIN)}");
            }

            var verifyPin = await _cryptoProvider.AreEqual(request.NewPin, customer.Pin, customer.PinSalt);
            if (verifyPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.OLD_PIN_MATCH,
                        _messageProvider.GetMessage(ResponseCodes.OLD_PIN_MATCH));

            }

            var newPinSalt = await _cryptoProvider.GenerateSalt();
            var newPinHash = await _cryptoProvider.GenerateHash(request.NewPin, newPinSalt);

            customer.Pin = newPinHash;
            customer.PinSalt = newPinSalt;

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
