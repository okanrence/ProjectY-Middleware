using System;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class UserDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Bvn { get; set; }
        public DateTime? LastLogin { get; set; }
    }
}