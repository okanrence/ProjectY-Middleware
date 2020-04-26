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
                    BVN = "22200000001",
                    DateOfBirth = "01-May-1956",
                    Email = "john1@doe.com",
                    FirstName = "John",
                    Gender = "Male",
                    LastName = "Doe1",
                    LgaOfOrigin = "Eti-Osa",
                    LgaOfResidence = "Eti-Osa",
                    MaritalStatus = "Married",
                    MiddleName = "A.",
                    PhoneNumber1 = "08000000001",
                    Title = "Mr"
                },
                 new NIBSSResponse(){
                    BVN = "22200000002",
                    DateOfBirth = "02-May-1956",
                    Email = "john2@doe.com",
                    FirstName = "John2",
                    Gender = "Male",
                    LastName = "Doe2",
                    LgaOfOrigin = "Ikeja",
                    LgaOfResidence = "Ikeja",
                    MaritalStatus = "Single",
                    MiddleName = "B.",
                    PhoneNumber1 = "08000000002",
                    Title = "Mr"
                },
                new NIBSSResponse(){
                    BVN = "22200000003",
                    DateOfBirth = "03-May-1956",
                    Email = "john3@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe3",
                    LgaOfOrigin = "Alimosho",
                    LgaOfResidence = "Alimosho",
                    MaritalStatus = "Married",
                    MiddleName = "C.",
                    PhoneNumber1 = "08000000003",
                    Title = "Mrs"
                },

                new NIBSSResponse(){
                    BVN = "22200000004",
                    DateOfBirth = "04-May-1956",
                    Email = "john4@doe.com",
                    FirstName = "John4",
                    Gender = "Male",
                    LastName = "Doe4",
                    LgaOfOrigin = "Kosofe",
                    LgaOfResidence = "Kosofe",
                    MaritalStatus = "Single",
                    MiddleName = "D.",
                    PhoneNumber1 = "08000000004",
                    Title = "Mr"
                },
                new NIBSSResponse(){
                    BVN = "22200000005",
                    DateOfBirth = "05-May-1956",
                    Email = "john5@doe.com",
                    FirstName = "John",
                    Gender = "Male",
                    LastName = "Doe5",
                    LgaOfOrigin = "Epe",
                    LgaOfResidence = "Epe",
                    MaritalStatus = "Married",
                    MiddleName = "E.",
                    PhoneNumber1 = "08000000005",
                    Title = "Mr"
                },

                new NIBSSResponse(){
                    BVN = "22200000006",
                    DateOfBirth = "06-May-1956",
                    Email = "john6@doe.com",
                    FirstName = "John6",
                    Gender = "Female",
                    LastName = "Doe6",
                    LgaOfOrigin = "Lagos Mainland",
                    LgaOfResidence = "Lagos Mainland",
                    MaritalStatus = "Single",
                    MiddleName = "F.",
                    PhoneNumber1 = "08000000006",
                    Title = "Mr"
                },
                new NIBSSResponse(){
                    BVN = "22200000007",
                    DateOfBirth = "07-May-1956",
                    Email = "john3@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe7",
                    LgaOfOrigin = "Ede North",
                    LgaOfResidence = "Ede North",
                    MaritalStatus = "Married",
                    MiddleName = "G.",
                    PhoneNumber1 = "08000000007",
                    Title = "Mrs"
                },

                new NIBSSResponse(){
                    BVN = "22200000008",
                    DateOfBirth = "08-May-1956",
                    Email = "john8@doe.com",
                    FirstName = "John8",
                    Gender = "Male",
                    LastName = "Doe8",
                    LgaOfOrigin = "Gwarimpa",
                    LgaOfResidence = "Gwarimpa",
                    MaritalStatus = "Single",
                    MiddleName = "H.",
                    PhoneNumber1 = "08000000008",
                    Title = "Mr"
                },
                new NIBSSResponse(){
                    BVN = "22200000009",
                    DateOfBirth = "09-May-1956",
                    Email = "john9@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe9",
                    LgaOfOrigin = "Aiyedaade",
                    LgaOfResidence = "Aiyedaade",
                    MaritalStatus = "Married",
                    MiddleName = "I.",
                    PhoneNumber1 = "08000000009",
                    Title = "Mrs"
                },

                new NIBSSResponse(){
                    BVN = "22200000010",
                    DateOfBirth = "10-May-1956",
                    Email = "john10@doe.com",
                    FirstName = "John10",
                    Gender = "Male",
                    LastName = "Doe10",
                    LgaOfOrigin = "Egbedore",
                    LgaOfResidence = "Egbedore",
                    MaritalStatus = "Single",
                    MiddleName = "J.",
                    PhoneNumber1 = "08000000010",
                    Title = "Mr"
                }
            };
        }

        public Task<ValidatorResponse> ValidateBVN(string bvn)
        {
            var result = new ValidatorResponse();
            var bvnResult = _nibbsResponses.FirstOrDefault(x => x.BVN == bvn);
            if (bvnResult == null)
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
