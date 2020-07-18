using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ProjectY.Middleware.Shared.DAO
{
    public class UnitOfWorkSession : IUnitOfWorkSession
    {
        readonly IDbTransaction _dbTransaction;

        public UnitOfWorkSession(IDbConnection dbConnection)
        {
            _dbTransaction = dbConnection.BeginTransaction();
        }
        public void Commit()
        {
            _dbTransaction.Commit();
        }

        public void Rollback()
        {
            _dbTransaction.Rollback();
        }

        public IDbTransaction GetDbTransaction()
        {
            return _dbTransaction;
        }
    }
}
