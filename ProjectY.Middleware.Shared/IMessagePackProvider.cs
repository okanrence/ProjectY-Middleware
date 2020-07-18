using ProjectY.Middleware.Shared.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared
{
    public interface IMessagePackProvider
    {
        MessagePack GetPack();
    }
}
