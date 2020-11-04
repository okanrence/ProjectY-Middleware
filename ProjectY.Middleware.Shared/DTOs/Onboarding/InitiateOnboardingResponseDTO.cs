using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class InitiateOnboardingResponseDTO : ReferenceDTO
    {
      public  string AccountNumber { get; set; }
      public  bool IsNewCustomer { get; set; }
    }
}
