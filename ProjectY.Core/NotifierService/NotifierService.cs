using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.SmsService
{
    public class NotifierService : INotifier
    {
        private readonly IOptions<SmsProviderSetting> _smsProviderSetting;
        static string _channelId;
        static string _channelKey;
        static string _countryId;
        static string _accountNumber;
        readonly ILogger _logger;
        private const string _successStatusCode = "00";

        public NotifierService(IOptions<SmsProviderSetting> smsProviderSetting, ILogger<NotifierService> logger)
        {
            _smsProviderSetting = smsProviderSetting;
            _channelId = _smsProviderSetting.Value.ChannelId;
            _channelKey = _smsProviderSetting.Value.ChannelKey;
            _countryId = _smsProviderSetting.Value.CountryId;
            _accountNumber = _smsProviderSetting.Value.AccountNumber;
            _logger = logger;
        }

        public async Task SendSMS(string phoneNumber, string message, string accountNumber)
        {
            var smsAccountNumber = accountNumber;
            if (string.IsNullOrEmpty(accountNumber))
            {
                smsAccountNumber = _accountNumber;
            }
            try
            {
                var request = new SmsRequest
                {
                    RequestId = GenerateReference(),
                    AccountNumber = smsAccountNumber,
                    PhoneNumber = CleanUpNumber(phoneNumber),
                    Message = message,
                    ChannelId = _channelId,
                    ChannelKey = _channelKey,
                    CountryId = _countryId
                };

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(_smsProviderSetting.Value.SMSBaseEndPoint);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue($"{_smsProviderSetting.Value.RequestFormat}"));

                    var requestJson = JsonConvert.SerializeObject(request);

                    var response = await client.PostAsync(_smsProviderSetting.Value.SendSMSEndPoint, new StringContent(requestJson, Encoding.UTF8, _smsProviderSetting.Value.RequestFormat));
                    var responseMsg = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"SMS-RESPONSE: {responseMsg}");
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        var smsResponse = JsonConvert.DeserializeObject<SmsResponse>(responseMsg);
                        if (smsResponse.ResponseCode != _successStatusCode)
                        {
                            _logger.LogWarning($"Failed to send SMS to {request.PhoneNumber} for {request.AccountNumber} ;  Response: {smsResponse.ResponseCode} - {smsResponse.ResponseMessage}");
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"Failed to send SMS to {request.PhoneNumber} for {request.AccountNumber} : Response : {response.StatusCode}");
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogInformation($"Error sending sms for {smsAccountNumber} to {phoneNumber}", ex);
            }
        }


        public static string CleanUpNumber(string input)
        {
            input = (new string(input.Where(char.IsDigit).ToArray())).Trim('0');
            return input;
        }

        internal string GenerateReference()
        {
            return Guid.NewGuid().ToString();
        }
        public Task SendEmail(string emailAddress, string message)
        {
            throw new NotImplementedException();
        }

    }
}
