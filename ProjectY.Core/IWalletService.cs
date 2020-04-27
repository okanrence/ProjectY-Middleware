using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IWalletService
    {
        Task<BasicResponse> FundWallet(long userId, FundWalletRequestDTO request); 
    } 
}
