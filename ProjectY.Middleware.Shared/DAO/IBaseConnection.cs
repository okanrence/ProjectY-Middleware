using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IBaseConnection
    {
        IUnitOfWorkSession Begin();
        void Join(IUnitOfWorkSession token);

    }
}
