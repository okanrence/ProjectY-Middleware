using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiatePinResetDTO
    {
        public string QuestionReference { get; set; }
        public string Question { get; set; }
    }
}
