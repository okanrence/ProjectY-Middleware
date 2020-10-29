using ProjectY.Middleware.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared
{
    public class TemplateSettings
    {
        public TemplatePack[] TemplatePacks { get; set; }
       

    }

    public class TemplatePack
    {
        public string Name { get; set; }
        public string Location { get; set; }
    }
}
