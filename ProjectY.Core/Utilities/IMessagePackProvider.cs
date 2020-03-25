using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface IMessagePackProvider
    {
        MessagePack GetPack();
    }
}
