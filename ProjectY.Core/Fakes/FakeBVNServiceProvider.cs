using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeBvnServiceProvider : IBvnServiceProvider
    {
        private static ICollection<BvnDetailsDTO> _bvnDetails;
        public FakeBvnServiceProvider()
        {
            BuildMockData();

        }

        private static void BuildMockData()
        {
            _bvnDetails = new List<BvnDetailsDTO>()
            {
                new BvnDetailsDTO()
                {
                    Bvn = "22200000001",
                    DateOfBirth = Convert.ToDateTime("01-May-1956"),
                    Email = "john1@doe.com",
                    FirstName = "John",
                    Gender = "Male",
                    LastName = "Doe1",
                    MiddleName = "A.",
                    PhoneNumber = "08000000001",
                    Title = "Mr"
                },
                 new BvnDetailsDTO(){
                    Bvn = "22200000002",
                    DateOfBirth = Convert.ToDateTime("02-May-1956"),
                    Email = "john2@doe.com",
                    FirstName = "John2",
                    Gender = "Male",
                    LastName = "Doe2",
                    MiddleName = "B.",
                    PhoneNumber = "08000000002",
                    Title = "Mr"
                },
                new BvnDetailsDTO(){
                    Bvn = "22200000003",
                    DateOfBirth = Convert.ToDateTime("03-May-1956"),
                    Email = "john3@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe3",
                    MiddleName = "C.",
                    PhoneNumber = "08000000003",
                    Title = "Mrs"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000004",
                    DateOfBirth = Convert.ToDateTime("04-May-1956"),
                    Email = "john4@doe.com",
                    FirstName = "John4",
                    Gender = "Male",
                    LastName = "Doe4",
                    MiddleName = "D.",
                    PhoneNumber = "08000000004",
                    Title = "Mr"
                },
                new BvnDetailsDTO(){
                    Bvn = "22200000005",
                    DateOfBirth = Convert.ToDateTime("05-May-1956"),
                    Email = "john5@doe.com",
                    FirstName = "John",
                    Gender = "Male",
                    LastName = "Doe5",
                    MiddleName = "E.",
                    PhoneNumber = "08000000005",
                    Title = "Mr"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000006",
                    DateOfBirth = Convert.ToDateTime("06-May-1956"),
                    Email = "john6@doe.com",
                    FirstName = "John6",
                    Gender = "Female",
                    LastName = "Doe6",
                    MiddleName = "F.",
                    PhoneNumber = "08000000006",
                    Title = "Mr"
                },
                new BvnDetailsDTO(){
                    Bvn = "22200000007",
                    DateOfBirth = Convert.ToDateTime("07-May-1956"),
                    Email = "john3@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe7",
                    MiddleName = "G.",
                    PhoneNumber = "08000000007",
                    Title = "Mrs"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000008",
                    DateOfBirth = Convert.ToDateTime("08-May-1956"),
                    Email = "john8@doe.com",
                    FirstName = "John8",
                    Gender = "Male",
                    LastName = "Doe8",
                    MiddleName = "H.",
                    PhoneNumber = "08000000008",
                    Title = "Mr"
                },
                new BvnDetailsDTO(){
                    Bvn = "22200000009",
                    DateOfBirth = Convert.ToDateTime("09-May-1956"),
                    Email = "john9@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe9",
                    MiddleName = "I.",
                    PhoneNumber = "08000000009",
                    Title = "Mrs"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000010",
                    DateOfBirth = Convert.ToDateTime("10-May-2020"),
                    Email = "john10@doe.com",
                    FirstName = "John10",
                    Gender = "Male",
                    LastName = "Doe10",
                    MiddleName = "J.",
                    PhoneNumber = "08000000010",
                    Title = "Mr"
                }
            };
        }

        public Task<PayloadResponse<BvnDetailsDTO>> GetBVNDetails(string bvn)
        {
            var result = new PayloadResponse<BvnDetailsDTO>();
            var bvnResult = _bvnDetails.FirstOrDefault(x => x.Bvn == bvn);
            if (bvnResult == null)
            {
                return Task.FromResult(ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, "Invalid BVN"));
            };

            result.IsSuccessful = true;
            result.SetPayload(bvnResult);
            return Task.FromResult(result);

        }


    }
}
