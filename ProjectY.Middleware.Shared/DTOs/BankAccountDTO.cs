using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BankAccountDTO
    {
        public string Number { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; }
        public string ProductCode { get; set; }
        public AccountBalanceDTO Balance { get; set; }
        public bool IsDebitable { get; set; }
        public string Cif { get; set; }
        public string SolId { get; set; }
        [JsonIgnore]
        public string RelationshipManagerId { get; set; }
        public RmDetails RmDetails { get; set; }
        public string FirstContactEmail { get; set; }
    }
}
