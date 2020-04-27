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
                    ["001"] = "OTP is invalid",
                    ["002"] = "OTP is expired",
                    ["003"] = "Invalid Request",
                    ["004"] = "Could not find user profile",
                    ["005"] = "User already exists.",
                    ["006"] = "Invalid BVN supplied.",
                    ["007"] = "Phone number is not valid.",
                    ["008"] = "Password entered does not match the required format.",
                    ["009"] = "Pin entered does not match the required format.",
                    ["010"] = "Invalid username or password",
                    ["011"] = "Invalid session.",
                    ["012"] = "An error occured while processing this request",
                    ["013"] = "Date of Birth must be less than or equal to the minimum age range.",
                    ["014"] = "No pin set for this user yet.",
                    ["015"] = "The new pin must be different from the old pin.",
                    ["016"] = "Old pin supplied is incorrect",
                    ["017"] = "Old password supplied is incorrect.",
                    ["018"] = "The new password must be different from the old password.",
                    ["019"] = "Profile is locked. Please call contact center",
                    ["020"] = "Profile is disabled, Please call contact center",
                    ["021"] = "New device detected. Please register device to continue",
                    ["022"] = "Device limit has been reached for this user",
                    ["023"] = "This device has not been registered to this user",
                    ["024"] = "This device is has been disabled",
                    ["025"] = "This device is already registered to another user",
                    ["026"] = "Answer is incorrect",
                    ["030"] = "Account does not exist.",
                    ["031"] = "Account type not allowed for this purpose.",
                    ["032"] = "Sorry, no request for this reference was found.",
                    ["033"] = "This account is already linked to this wallet.",
                    ["034"] = "There is no account linked to this wallet.",
                    ["035"] = "Transaction pin supplied is incorrect.",
                    ["036"] = "Sorry, insufficient fund to complete transaction."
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