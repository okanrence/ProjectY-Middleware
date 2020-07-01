using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiateActivateDeviceRequestDTO : BaseActivateDeviceRequestDTO
    {
        public bool ShouldActivateDevice { get; set; }

        public new bool IsValid(out string problemSource)
        {
            
            if (!ShouldActivateDevice)
            {
                problemSource = "Should Activate Device not true";
                return false;
            }
            return base.IsValid(out problemSource);
        }
    }
}
