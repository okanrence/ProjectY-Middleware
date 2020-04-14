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
                    ["006"] = "Invalid BVN supplied.",
                    ["007"] = "Sorry PHONENUMBER is not valid.",
                    ["008"] = "Sorry the PASSWORD entered does not match the required format.",
                    ["009"] = "Sorry the PIN entered does not match the required format.",
                    ["010"] = "Ensure that the username and password supplied is correct.",
                    ["011"] = "Session token is invalid.",
                    ["012"] = "A General error occuredin the system.",
                    ["013"] = "Date of Birth must be less than or equal to the minimum age range.",
                    ["014"] = "No pin set for this user yet.",
                    ["015"] = "The New Pin must be different from the old Pin.",
                    ["016"] = "Old Pin supplied is not correct",
                    ["017"] = "Old Password supplied is not correct.",
                    ["018"] = "The New Password must be different from the old password.",
                    ["019"] = "Account is locked contact the admin.",
                    ["020"] = "Account is disabled, contact the admin.",
                    ["021"] = "Incorrect answer to security question."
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