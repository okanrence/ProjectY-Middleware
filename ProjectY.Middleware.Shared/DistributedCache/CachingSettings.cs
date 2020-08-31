using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DistributedCache
{
    public class CachingSettings
    {
        public int DefaultSlidingExpirySeconds { get; set; }
        public int DefaultAbsoluteExpirySeconds { get; set; }
    }
}
