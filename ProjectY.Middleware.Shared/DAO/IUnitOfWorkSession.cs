using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IUnitOfWorkSession
    {
        void Commit();
        void Rollback();
    }
}
