using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjectY.Middleware.Core.Utilities
{
    public class Util
    {
        static JsonSerializerSettings settings = new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Ignore };
        public static bool IsEmail(string input)
        {
            var regEx = new Regex(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$");

            return regEx.IsMatch(input);
        }

        public static string MaskPhoneNumber(string phonenumber)
        {
            if (phonenumber.Length > 3)
            {
                var lastDigits = phonenumber.Substring(phonenumber.Length - 4, 4);
                var maskedPhonenumber = string.Concat(new String('*', phonenumber.Length - lastDigits.Length), lastDigits);
                phonenumber = maskedPhonenumber;
            }

            return phonenumber;
        }

        public static string SerializeAsJson<T>(T item)
        {
            return JsonConvert.SerializeObject(item);
        }

        public static T DeserializeFromJson<T>(string input)
        {

            return JsonConvert.DeserializeObject<T>(input, settings);
        }

        public static string SerializeAsXml<T>(T item)
        {
            if (item == null) return string.Empty;
            System.Xml.Serialization.XmlSerializer xsSubmit = new System.Xml.Serialization.XmlSerializer(typeof(T));

            using var sw = new StringWriter();
            using System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sw);
            xsSubmit.Serialize(writer, item);
            return sw.ToString();
        }

        public static T DeserializeAsXml<T>(string input)
        {
            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
            using TextReader reader = new StringReader(input);
            return (T)serializer.Deserialize(reader);
        }
    }
}
