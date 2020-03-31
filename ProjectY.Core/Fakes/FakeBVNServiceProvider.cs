using ProjectY.Middleware.Core.Providers;
using Services_BVN;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeBvnServiceProvider : IBnvServiceProvider
    {
        public Task<ValidatorResponse> ValidateBVN(string bvn)
        {

            var result = new ValidatorResponse()
            {
                Result = new NIBSSResponse()
                {
                    BVN = bvn,
                    DateOfBirth = "12-May-1956",
                    Email = "test@bvn.com",
                    FirstName = "Lanre",
                    Gender = "M",
                    LastName = "Okanrende",
                    LgaOfOrigin = "Eti-Osa",
                    LgaOfResidence = "Eti-Osa",
                    MaritalStatus = "Married",
                    MiddleName = "O.",
                    PhoneNumber1 = "080290345569",
                    Title = "Mr"
                },
                Status = new Response()
                {
                    ResponseCode = "00"
                }
            };

            return Task.FromResult(result);
        }
    }
}
