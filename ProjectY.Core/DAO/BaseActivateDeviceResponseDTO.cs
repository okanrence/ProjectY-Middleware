using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DAO
{
    public class BaseActivateDeviceResponseDTO
    {
        public User user { get; set; }
        public Device device { get; set; }
    }
}
