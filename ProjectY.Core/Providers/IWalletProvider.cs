using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IWalletProvider
    {
        Task CreateWallet(CreateWalletDTO createWalletDTO);
    }
}
