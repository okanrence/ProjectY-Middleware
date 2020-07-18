using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared;

namespace ProjectY.Middleware.Core.OtpProvider
{
    public class OtpService : IOtpService
    {
        private readonly IOtpDAO _otpDAO;
        private readonly ICodeGenerator _codeGenerator;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly SystemSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly INotificationService _notifier;

        public OtpService(IOtpDAO otpDAO, ICodeGenerator codeGenerator, ICryptoProvider cryptoService,
            IOptions<SystemSettings> settingsProvider, IMessageProvider messageProvider, INotificationService notifier)
        {
            _otpDAO = otpDAO;
            _codeGenerator = codeGenerator;
            _cryptoProvider = cryptoService;
            _settings = settingsProvider.Value;
            _messageProvider = messageProvider;
            _notifier = notifier;
        }
        public async Task<BasicResponse> SendOtpAsync(string phoneNumber, OtpPurpose otpPurpose)
        {
            var result = new BasicResponse(false);
            var otp = await _otpDAO.Find(phoneNumber, otpPurpose);
            var code = await _codeGenerator.GenerateAsync(_settings.CodeLength);
            var salt = await _cryptoProvider.GenerateSaltAsync();
            var message = GenerateMessage(code, otpPurpose);
            var ticket = _otpDAO.Begin();
          
            if (otp == null)
            {
                otp = new Otp
                {
                    Code = await _cryptoProvider.GenerateHashAsync(code, salt),
                    Salt = salt,
                    Purpose = otpPurpose,
                    PhoneNumber = phoneNumber,
                    IsActive = true
                };
              
                await _otpDAO.Add(otp);
            }
            else
            {
                otp.IsActive = true;
                otp.Salt = salt;
                otp.Code = await _cryptoProvider.GenerateHashAsync(code, salt);
                await _otpDAO.Update(otp);
            }

            ticket.Commit();

            _ = _notifier.SendSMSAsync(phoneNumber, message);
            result.IsSuccessful = true;
            return result;
        }

        private string GenerateMessage(string code, OtpPurpose otpPurpose)
        {
            var template = _messageProvider.GetOtpMessage(otpPurpose);
            return string.Format(template, code);
        }

        public async Task<BasicResponse> ValidateOtpAsync(string phoneNumber, string otpValue, OtpPurpose otpPurpose)
        {
                var otp = await _otpDAO.Find(phoneNumber, otpPurpose);
            if (otp == null)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_OTP,
                                                           _messageProvider.GetMessage(ResponseCodes.INVALID_OTP));
            }

            if ((DateTime.UtcNow > otp.DateCreated.AddMinutes(_settings.OtpDuration)))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.EXPIRED_OTP,
                                                           _messageProvider.GetMessage(ResponseCodes.EXPIRED_OTP));
            }

            if (!(await _cryptoProvider.AreEqualAsync(otpValue, otp.Code, otp.Salt)))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_OTP,
                    _messageProvider.GetMessage(ResponseCodes.INVALID_OTP));
            }

            await _otpDAO.Deactivate(phoneNumber, otpPurpose);


            return new BasicResponse(true);
        }
    }
}
