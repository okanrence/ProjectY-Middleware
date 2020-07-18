using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors
{

    public interface ISmsProcessor
    {
        Task SendSMSAsync(string phoneNumber, string message, string accountNumber = null);
    }

}
