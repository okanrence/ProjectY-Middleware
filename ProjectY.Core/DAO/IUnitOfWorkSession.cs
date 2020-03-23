using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IUnitOfWorkSession
    {
        void Commit();
        void Rollback();
    }
}
