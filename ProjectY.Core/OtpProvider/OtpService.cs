using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.OtpProvider
{
    public class OtpService : IOtpService
    {
        private readonly IOtpDAO _otpDAO;
        private readonly ICodeGenerator _codeGenerator;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly SystemSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly INotifier _notifier;

        public OtpService(IOtpDAO otpDAO, ICodeGenerator codeGenerator, ICryptoProvider cryptoService,
            IOptions<SystemSettings> settingsProvider, IMessageProvider messageProvider, INotifier notifier)
        {
            _otpDAO = otpDAO;
            _codeGenerator = codeGenerator;
            _cryptoProvider = cryptoService;
            _settings = settingsProvider.Value;
            _messageProvider = messageProvider;
            _notifier = notifier;
        }
        public async Task<BasicResponse> SendOtp(string username, OtpPurpose otpPurpose)
        {
            var result = new BasicResponse(false);
            var oldOtp = await _otpDAO.FindByDesc(username, otpPurpose);
            var code = await _codeGenerator.Generate(_settings.CodeLength);
            var salt = await _cryptoProvider.GenerateSalt();
            var message = GenerateMessage(code, otpPurpose);
            
            var newOtp = new Otp
            {
                Code = await _cryptoProvider.GenerateHash(code, salt),
                Salt = salt,
                Purpose = otpPurpose,
                UserId = username,
                DateCreated = DateTime.UtcNow
            };

            if (oldOtp == null)
            {
                await _otpDAO.Add(newOtp);
            }
            else
            {
                var ticket = _otpDAO.Begin(); 

                oldOtp.IsActive = false;

                await _otpDAO.Update(oldOtp);
                await _otpDAO.Add(newOtp);

                ticket.Commit();
            }

            _ = _notifier.SendSMS(username, message);
            result.IsSuccessful = true;
            return result;
        }

        private string GenerateMessage(string code, OtpPurpose otpPurpose)
        {
            var template = _messageProvider.GetOtpMessage(otpPurpose);
            return string.Format(template, code);
        }

        public async Task<BasicResponse> ValidateOtp(string username, string otpValue, OtpPurpose otpPurpose)
        {
            var otp = await _otpDAO.FindByDesc(username, otpPurpose);
            if (otp == null)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_OTP,
                                                           _messageProvider.GetMessage(ResponseCodes.INVALID_OTP));
            }

            if (!(await _cryptoProvider.AreEqual(otpValue, otp.Code, otp.Salt)))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_OTP,
                    _messageProvider.GetMessage(ResponseCodes.INVALID_OTP));
            }

            if ((DateTime.UtcNow > otp.DateCreated.AddMinutes(_settings.OtpDuration)))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.EXPIRED_OTP,
                                                           _messageProvider.GetMessage(ResponseCodes.EXPIRED_OTP));
            }

            if (!otp.IsActive)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_OTP,
                                                           _messageProvider.GetMessage(ResponseCodes.INVALID_OTP));
            }
            return new BasicResponse(true);
        } 
    }
}
