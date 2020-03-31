using ProjectY.Middleware.Core.Models;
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
                    ["005"] = "Sorry the customer already exist in the database.",
                    ["006"] = "Sorry an error occured in the server while processing your request.",
                    ["007"] = "Sorry the operation to create this customer failed.",
                    ["008"] = "The BVN entered is not valid or correct."
                },

            };

            var messages = new Dictionary<OtpPurpose, string>
            {
                [OtpPurpose.ONBOARDING] = "Please use {0} to complete your onboarding",
                [OtpPurpose.DEVICE_SWITCH] = "Please use {0} to complete your device switching"
            };
            pack.NotificationMessages = messages;
            return pack;
        }

    }
}