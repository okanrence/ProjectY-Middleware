using System;
using System.Collections.Generic;
using System.Text;
using ProjectY.Middleware.Shared.Models;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class LoginResponseDTO
    {
        public string AuthToken { get; set; }
        public OnboardingStatus OnboardingStatus { get; set; }
        public UserDTO UserDetails { get; set; }
    }
}
