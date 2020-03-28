using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeWalletProvider : IWalletProvider
    {
        public Task CreateWallet(CreateWalletDTO createWalletDTO)
        {
            return Task.CompletedTask;

        }
    }
}
