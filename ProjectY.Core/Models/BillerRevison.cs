using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class BillerRevision
    {
        public int Id { get; set; }
        public string Revision { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
