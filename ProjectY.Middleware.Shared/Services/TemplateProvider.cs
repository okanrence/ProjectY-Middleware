using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.Services
{


    public class TemplateProvider : ITemplateProvider
    {
        private readonly TemplateSettings _settings;
        private const string FILE_EXTENSION = ".json";
        private readonly IDictionary<string, string> _templates;
        private readonly ILogger _logger;
        public TemplateProvider(IOptions<TemplateSettings> settingsProvider,
            ILogger<MessagePackProvider> logger)
        {
            _settings = settingsProvider.Value;
            _logger = logger;
            _templates = new Dictionary<string, string>(1);
            LoadTemplates();
        }

        private void LoadTemplates()
        {
            try
            {
                foreach (var template in _settings.TemplatePacks)
                {
                    if (!File.Exists(template.Location))
                    {
                        _logger.LogWarning($"{template.Name} file not found . file location - {0}",
                            new[] { template.Location });
                        continue;
                    }

                    _templates[template.Name] = File.ReadAllText(template.Location);
                }

            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to create default");
            }


        }

        public Task<string> GetContent(string name)
        {
            string content = _templates[name];
            return Task.FromResult(content);
        }
    }
}
