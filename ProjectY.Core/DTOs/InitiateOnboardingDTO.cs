using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiateOnboardingDTO
    {
        [Required]
        [MinLength(2)]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MinLength(2)]
        [MaxLength(50)]
        public string LastName { get; set; }

        [MinLength(2)]
        [MaxLength(50)]
        public string MiddleName { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
        public bool SourceIsBvn { get; set; }
    }
}
