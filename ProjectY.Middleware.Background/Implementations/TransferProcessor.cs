using Hangfire;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Math.EC.Rfc7748;
using Org.BouncyCastle.Ocsp;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Background.Implementations
{
    public class TransferProcessor : ITransferProcessor
    {
        private readonly IJobDAO _jobDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IBankingServicesProcessor _bankProcessor;
        private readonly IUserDAO _userDAO;
        private readonly IFipProcessor _fipProcessor;
        private readonly ITransferDAO _transferDAO;
        private readonly IBeneficiaryDAO _beneficiaryDAO;
        private readonly SystemSettings _settings;

        public TransferProcessor(IJobDAO jobDAO, ICryptoProvider cryptoProvider, IBankingServicesProcessor bankProcessor, IUserDAO userDAO, IOptions<SystemSettings> settings, IFipProcessor fipProcessor, ITransferDAO transferDAO, IBeneficiaryDAO beneficiaryDAO)
        {
            _jobDAO = jobDAO;
            _cryptoProvider = cryptoProvider;
            _bankProcessor = bankProcessor;
            _userDAO = userDAO;
            _fipProcessor = fipProcessor;
            _transferDAO = transferDAO;
            _beneficiaryDAO = beneficiaryDAO;
            _settings = settings.Value;
        }

        public Task ScheduledTransfers()
        {
            throw new NotImplementedException();
        }
    }
}
