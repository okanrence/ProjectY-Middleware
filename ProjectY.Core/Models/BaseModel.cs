using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public abstract class BaseModel
    {
        public long Id { get; set; }
        public DateTime DateCreated  => DateTime.Now;

    }
}
