using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class OnboardingService : IOnboardingService
    {
        public Task CompleteOnboarding(CompleteOnboardingDTO request)
        {

            throw new NotImplementedException();
        }

        public Task InitiateOnboarding(InitiatieOnboardingDTO request)
        {
             //TODO : Validations
             //check if phone already exists in RegistrationDAO
             //Call reserve profile
             //Send OTP
             //Insert into registration table
             //return response


            throw new NotImplementedException();
        }

        public Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, DateTime dateOfBirth)
        {
            throw new NotImplementedException();
        }
    }
}
