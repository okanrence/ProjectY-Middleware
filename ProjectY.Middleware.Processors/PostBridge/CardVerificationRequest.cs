using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.PostBridge
{

    public class CardVerificationRequest
    {
        public List<KeyValue> KeyValueList { get; set; }
    }
    public class KeyValue
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    
}
