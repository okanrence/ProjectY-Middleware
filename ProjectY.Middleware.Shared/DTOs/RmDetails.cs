using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ProjectY.Middleware.Shared.DTOs
{
   public class RmDetails
    {
        public string Name { get; set; }
        [JsonIgnore]
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
