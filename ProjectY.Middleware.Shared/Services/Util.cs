using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace ProjectY.Middleware.Shared.Services
{
    public class Util
    {
        static JsonSerializerSettings settings = new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Ignore };
        public static bool IsEmail(string input)
        {
            var regEx = new Regex(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$");

            return regEx.IsMatch(input);
        }

        public static string GenerateServerReference()
        {
            return DateTime.Now.Ticks.ToString();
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

        public static string MaskPan(string pan)
        {
            var firstDigits = pan.Substring(0, 6);
            var lastDigits = pan.Substring(pan.Length - 4, 4);

            var requiredMask = new string('X', pan.Length - firstDigits.Length - lastDigits.Length);

            var maskedString = string.Concat(firstDigits, requiredMask, lastDigits);
            return Regex.Replace(maskedString, ".{4}", "$0 ").Trim();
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
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            var settings = new XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = true
            };
            using var sw = new StringWriter();
            using XmlWriter writer = XmlWriter.Create(sw, settings);
            serializer.Serialize(writer, item, emptyNamespaces);
            return sw.ToString();
        }

        public static T DeserializeAsXml<T>(string input)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            XmlReaderSettings settings = new XmlReaderSettings();
            using StringReader textReader = new StringReader(input);
            using XmlReader xmlReader = XmlReader.Create(textReader, settings);
            return (T)serializer.Deserialize(xmlReader);
        }
    }
}
