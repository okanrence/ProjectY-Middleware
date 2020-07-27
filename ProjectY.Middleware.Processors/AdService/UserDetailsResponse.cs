using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.AdService
{
    public class UserDetailsResponse
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string Department { get; set; }
        public string MobileNo { get; set; }
        public string ManagerName { get; set; }
        public string ManagerDepartment { get; set; }
        public string Groups { get; set; }
        public string RequestId { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public bool IsSuccessful()
        {
            return ResponseCode == "00";
        }
    }
}
