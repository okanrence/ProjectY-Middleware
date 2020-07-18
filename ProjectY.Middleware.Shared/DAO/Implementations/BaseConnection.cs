using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ProjectY.Middleware.Shared.DAO
{
    public class BaseConnection : IBaseConnection
    {
        protected readonly IDbConnection _dbConnection;
        protected UnitOfWorkSession UnitOfWorkSession;

        public BaseConnection(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public IUnitOfWorkSession Begin()
        {
            if (_dbConnection.State != ConnectionState.Open)
            {
                _dbConnection.Open();
            }

            UnitOfWorkSession = new UnitOfWorkSession(_dbConnection);

            return UnitOfWorkSession;
        }

        public void Join(IUnitOfWorkSession token)
        {
            this.UnitOfWorkSession = (UnitOfWorkSession)token;
        }
    }
}
