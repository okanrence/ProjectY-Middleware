using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;


namespace ProjectY.Middleware.Shared.Services
{


    public class MessagePackProvider : IMessagePackProvider
    {
        private readonly MessagesSettings _settings;
        private const string FILE_EXTENSION = ".json";
        private readonly IDictionary<int, MessagePack> _packs;
        private readonly ILogger _logger;
        public MessagePackProvider(IOptions<MessagesSettings> settingsProvider,
            ILogger<MessagePackProvider> logger)
        {
            _settings = settingsProvider.Value;
            _logger = logger;
            _packs = new Dictionary<int, MessagePack>(1);
            CreateMessagePacks();
        }

        private void CreateMessagePacks()
        {
            var serializer = JsonSerializer.CreateDefault();

            try
            {
                var pack = new MessagePack(_settings.DefaultMessage);
                var location = $"{_settings.FileLocation}{FILE_EXTENSION}";
                if (!File.Exists(location))
                {
                    _logger.LogWarning("Message pack file not found . file location - {0}",
                        new[] { location });
                    return;
                }
                var reader = File.OpenText(location);

                pack.Mappings = (Dictionary<string, string>)serializer.Deserialize(reader, typeof(Dictionary<string, string>));
                var messages = new Dictionary<OtpPurpose, string>();
                if (!string.IsNullOrEmpty(_settings.NewDeviceMessage))
                {
                    messages[OtpPurpose.DEVICE_SWITCH] = _settings.NewDeviceMessage;
                }
                if (!string.IsNullOrEmpty(_settings.WalletOpeningMessage))
                {
                    messages[OtpPurpose.ONBOARDING] = _settings.WalletOpeningMessage;
                }
                pack.NotificationMessages = messages;
                _packs[1] = pack;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to message pack for language");
            }


        }

        public MessagePack GetPack()
        {
            return (_packs.TryGetValue(1, out var pack)) ? pack : null;
        }
    }
}
