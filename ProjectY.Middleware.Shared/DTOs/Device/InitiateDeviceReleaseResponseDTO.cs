using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class InitiateDeviceReleaseResponseDTO : QuestionDTO
    {
        public string ReleaseReference { get; set; }
    }
}
