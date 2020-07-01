using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class BaseActivateDeviceResponseDTO
    {
        public User user { get; set; }
        public Device device { get; set; }
    }
}
