using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CardRequestStatusDTO : CardRequestDTO
    {
        public CardStatus RequestStatus { get; set; }
    }

}
