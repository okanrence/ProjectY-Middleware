using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public class DocumentManager : IDocumentManager
    {
        private readonly SystemSettings _settings;

        public DocumentManager(IOptions<SystemSettings> settings)
        {
            _settings = settings.Value;
        }
        public async Task<string> GetDocumentAsync(string file)
        {
            var image = await File.ReadAllBytesAsync(file);
            return Convert.ToBase64String(image, Base64FormattingOptions.None);
        }

        public async Task RemoveDocumentAsync(string file)
        {
            if (File.Exists(file))
            {
                File.Delete(file);
            }
        }

        public async Task<string> SaveDocumentAsync(string filePath, string fileName, string rawData)
        {
            if (string.IsNullOrEmpty(rawData))
            {
                throw new Exception("No Data Supplied");
            }

            //string filePath = documentType == DocumentType.PICTURE ? _settings.SelfieDirectory : $"{_settings.DocumentDirectory}{Path.DirectorySeparatorChar}{userId}";


            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            var file = $"{filePath}{Path.DirectorySeparatorChar}{fileName}";
            await File.WriteAllBytesAsync(file, Convert.FromBase64String(rawData));
            return file;
        }

        public async Task<string> UpdateDocumentAsync(string file, string rawData)
        {
            if (string.IsNullOrEmpty(rawData))
            {
                return string.Empty;
            }

            if (!File.Exists(file))
            {
                File.Delete(file);
            }
            await File.WriteAllBytesAsync(file, Convert.FromBase64String(rawData));

            return file;
        }
    }
}
