using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeBvnServiceProvider : IBnvServiceProvider
    {
        private static ICollection<NIBSSResponse> _nibbsResponses;
        public FakeBvnServiceProvider()
        {
            BuildMockData();

        }

        private static void BuildMockData()
        {
            _nibbsResponses = new List<NIBSSResponse>()
            {
                new NIBSSResponse()
                {
                    BVN = "22100000000",
                    DateOfBirth = "12-May-1956",
                    Email = "john@doe.com",
                    FirstName = "John",
                    Gender = "Male",
                    LastName = "Doe",
                    LgaOfOrigin = "Eti-Osa",
                    LgaOfResidence = "Eti-Osa",
                    MaritalStatus = "Married",
                    MiddleName = "O.",
                    PhoneNumber1 = "08029034556",
                    Title = "Mr"
                },
                new NIBSSResponse()
                {
                    BVN = "22100000001",
                    DateOfBirth = "10-Apr-1992",
                    Email = "lasisi@elenupelebe.com",
                    FirstName = "Lasisi",
                    Gender = "Male",
                    LastName = "Elenu",
                    LgaOfOrigin = "Eti-Osa",
                    LgaOfResidence = "Eti-Osa",
                    MaritalStatus = "Married",
                    MiddleName = "Pelebe",
                    PhoneNumber1 = "08029100000",
                    Title = "Mr"
                },
                 new NIBSSResponse()
                {
                    BVN = "22100000002",
                    DateOfBirth = "10-Apr-2019",
                    Email = "tooyoung@goaway.com",
                    FirstName = "Too-Young",
                    Gender = "Male",
                    LastName = "Jing-Su",
                    LgaOfOrigin = "Eti-Osa",
                    LgaOfResidence = "Eti-Osa",
                    MaritalStatus = "Married",
                    MiddleName = "Koshi-DANU",
                    PhoneNumber1 = "08029100002",
                    Title = "Mr"
                },
            };
        }

        public Task<ValidatorResponse> ValidateBVN(string bvn)
        {
            var result = new ValidatorResponse();
            var bvnResult = _nibbsResponses.FirstOrDefault(x => x.BVN == bvn);
            if(bvnResult == null)
            {
                result.Status = new Response() { ResponseCode = "01", ResponseMessage = "Invalid BVN" };

                return Task.FromResult(result);
            };

            result.Status = new Response() { ResponseCode = "00", ResponseMessage = "Successful" };
            result.Result = bvnResult;
            return Task.FromResult(result);

        }

       
    }
}
