using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeMessagePackProvider : IMessagePackProvider
    {
        readonly IDictionary<int, MessagePack> _packs;
        public MessagePack GetPack()
        {
            return (_packs.TryGetValue(1, out var pack)) ? pack : null;
        }

        public FakeMessagePackProvider()
        {
            _packs = new Dictionary<int, MessagePack>(1)
            {
                { 1, GetMessagePack() },
            };
        }


        private MessagePack GetMessagePack()
        {
            var pack = new MessagePack("An error occurred")
            {
                Mappings = new Dictionary<string, string>
                {
                    ["001"] = "Invalid OTP",
                    ["002"] = "Expired OTP",
                    ["003"] = "Invalid Request",
                    ["004"] = "Could not find customer profile",
                }
            };
            return pack;
        }

    }
}