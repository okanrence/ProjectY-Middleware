using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CardRequestStatusDTO : CardRequestDTO
    {
        public Status RequestStatus { get; set; }
    }

}
