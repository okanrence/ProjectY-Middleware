using System;
using System.Collections.Generic;
using System.Text;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Core.DTOs
{
    public class LoginResponseDTO
    {
        public string AuthToken { get; set; }
        public OnboardingStatus OnboardingStatus { get; set; }
        public UserDTO UserDetails { get; set; }
    }
}
