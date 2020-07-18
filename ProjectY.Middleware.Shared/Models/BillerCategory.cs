using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class BillerCategory : BaseModel
    {
        public string BillerCategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
