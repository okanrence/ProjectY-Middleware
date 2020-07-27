using ProjectY.Middleware.Processors.BVNService;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeBVNServiceProcessor : IBvnProcessor
    {
        private static ICollection<BvnDetailsDTO> _bvnDetails;
        public FakeBVNServiceProcessor()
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
                },

                new BvnDetailsDTO(){
                     Bvn = "22200000011",
                    DateOfBirth = Convert.ToDateTime("11-May-1956"),
                    Email = "john11@doe.com",
                    FirstName = "John",
                    Gender = "Male",
                    LastName = "Doe11",
                    MiddleName = "A.",
                    PhoneNumber = "08000000011",
                    Title = "Mr"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000012",
                    DateOfBirth = Convert.ToDateTime("12-May-1956"),
                    Email = "john2@doe.com",
                    FirstName = "John12",
                    Gender = "Male",
                    LastName = "Doe12",
                    MiddleName = "B.",
                    PhoneNumber = "08000000012",
                    Title = "Mr"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000013",
                    DateOfBirth = Convert.ToDateTime("13-May-1956"),
                    Email = "john13@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe13",
                    MiddleName = "C.",
                    PhoneNumber = "08000000013",
                    Title = "Mrs"
                },

                new BvnDetailsDTO(){
                     Bvn = "22200000014",
                    DateOfBirth = Convert.ToDateTime("14-May-1956"),
                    Email = "john14@doe.com",
                    FirstName = "John14",
                    Gender = "Male",
                    LastName = "Doe14",
                    MiddleName = "D.",
                    PhoneNumber = "08000000014",
                    Title = "Mr"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000015",
                    DateOfBirth = Convert.ToDateTime("15-May-1956"),
                    Email = "john15@doe.com",
                    FirstName = "John",
                    Gender = "Male",
                    LastName = "Doe15",
                    MiddleName = "E.",
                    PhoneNumber = "08000000015",
                    Title = "Mr"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000016",
                    DateOfBirth = Convert.ToDateTime("16-May-1956"),
                    Email = "john16@doe.com",
                    FirstName = "John16",
                    Gender = "Female",
                    LastName = "Doe16",
                    MiddleName = "F.",
                    PhoneNumber = "08000000016",
                    Title = "Mr"
                },

                new BvnDetailsDTO(){
                     Bvn = "22200000017",
                    DateOfBirth = Convert.ToDateTime("17-May-1956"),
                    Email = "john17@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe17",
                    MiddleName = "G.",
                    PhoneNumber = "08000000017",
                    Title = "Mrs"
                },

                new BvnDetailsDTO(){
                     Bvn = "22200000018",
                    DateOfBirth = Convert.ToDateTime("18-May-1956"),
                    Email = "john18@doe.com",
                    FirstName = "John18",
                    Gender = "Male",
                    LastName = "Doe18",
                    MiddleName = "H.",
                    PhoneNumber = "08000000018",
                    Title = "Mr"
                },

                new BvnDetailsDTO(){
                     Bvn = "22200000019",
                    DateOfBirth = Convert.ToDateTime("19-May-1956"),
                    Email = "john19@doe.com",
                    FirstName = "John",
                    Gender = "Female",
                    LastName = "Doe19",
                    MiddleName = "I.",
                    PhoneNumber = "08000000019",
                    Title = "Mrs"
                },

                new BvnDetailsDTO(){
                    Bvn = "22200000020",
                    DateOfBirth = Convert.ToDateTime("20-May-1956"),
                    Email = "john20@doe.com",
                    FirstName = "John20",
                    Gender = "Male",
                    LastName = "Doe20",
                    MiddleName = "J.",
                    PhoneNumber = "08000000020",
                    Title = "Mr"
                },

            };
        }

        public Task<PayloadResponse<BvnDetailsDTO>> GetBvnDetailsAsync(string bvn)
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
