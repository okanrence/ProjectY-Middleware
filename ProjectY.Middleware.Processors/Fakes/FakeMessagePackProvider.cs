using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Processors.Fakes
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
                    ["E001"] = "Sorry, looks like you supplied an invalid OTP.",
                    ["E002"] = "Oops, this OTP has expired, kindly request another one.",
                    ["E003"] = "Invalid Request",
                    ["E004"] = "This user is already registered with us. wink! wink!!.",
                    ["E005"] = "Either the BVN or Date of birth is invalid. Please check and retry",
                    ["E006"] = "Phone number is not valid.",
                    ["E007"] = "Password does not match the required format.",
                    ["E008"] = "Pin does not match the required format.",
                    ["E009"] = "Invalid username or password",
                    ["E010"] = "Invalid session.",
                    ["E011"] = "Invalid age range supplied.",
                    ["E012"] = "The new pin must be different from the old pin.",
                    ["E013"] = "Invalid old pin supplied",
                    ["E014"] = "Old password supplied is incorrect.",
                    ["E015"] = "The new password must be different from the old password.",
                    ["E016"] = "Profile is locked. Please call contact center",
                    ["E017"] = "Profile is disabled, Please call contact center",
                    ["E018"] = "New device detected. Please register device to continue",
                    ["E019"] = "Device limit has been reached for your profile",
                    ["E020"] = "This device has not been registered to your profile",
                    ["E021"] = "This device is has been disabled",
                    ["E022"] = "This device is already registered to another user",
                    ["E023"] = "The security answer is not quite right, try to remeber the correct one.",
                    ["E024"] = "We encountered an error while trying to retrieve your cards. Please retry",
                    ["E025"] = "Card service error",
                    ["E026"] = "No matching cards.",
                    ["E027"] = "Seems this account is invalid. Please check and try again.",
                    ["E028"] = "We love you, but this account is not allowed",
                    ["E029"] = "Sorry we could not locate this request",
                    ["E030"] = "This request is status inconsistent",
                    ["E031"] = "User profile not found",
                    ["E032"] = "This request is mismatched",
                    ["E033"] = "Transaction pin supplied is incorrect.",
                    ["E034"] = "Username is already in use",
                    ["E035"] = "Phonenumber is already in use",
                    ["E036"] = "No secret questions found...quite strange!",
                    ["E037"] = "Hmmm, look like this BVN has already onboarded. Please login to the app with your credentials",
                    ["E038"] = "Account mismatch",
                    ["E039"] = "The beneficiary was not found",
                    ["E040"] = "The complaint was not found",
                    ["E041"] = "Account does not belong to this customer",
                    ["E042"] = "No email profiled for you",
                    ["E043"] = "No pin configured for your profile yet.",
                    ["E044"] = "This device already belongs to this user.",
                    ["E045"] = "Sorry you can not release the device you are currently logged in with.",
                    ["E046"] = "Device was not found",
                    ["E047"] = "Opps, one of our systems seem to have suffered a glitch. Please retry",
                   



                    ["E999"] = "Opps, something went wrong. This is on us, please try again",



                    ["AC05"] = "From our checks, you already have an account with us, Kindly onboard with your first bank card and account details",

                    ["PVC55"] = "Naaa..that pin is not quite right, try to remember the correct one",


                    ["PT1002"] = "We didn't find any cards for your account, we really tried",
                   
                    ["BMS900A9"] = "Invalid device number",

                   
                },

            };

            var messages = new Dictionary<OtpPurpose, string>
            {
                [OtpPurpose.ONBOARDING] = "Please use {0} to complete your onboarding.",
                [OtpPurpose.DEVICE_SWITCH] = "Please use {0} to complete your device switching.",
                [OtpPurpose.PASSWORD_RESET] = "Please use {0} to complete your password reset.",
                [OtpPurpose.QUESTIONS_RESET] = "Please use {0} to complete your secret questions reset."
            };
            pack.NotificationMessages = messages;
            return pack;
        }

    }
}