
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class GetDevicesResponseDTO
    {
        public string DeviceModel { get; set; }
        public string DeviceId { get; set; }
        public bool IsCurrentlyLoggedIn { get; set; }

        public GetDevicesResponseDTO()
        {
            IsCurrentlyLoggedIn = false;
        }
    }
}
