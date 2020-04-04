using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public class Validators : IValidators
    {

        readonly SystemSettings _settings;
        const int _maxPinLength = 6;
        public Validators(IOptions<SystemSettings> settingsProvider)
        {
            _settings = settingsProvider.Value;
        }
        public async Task<bool> IsValidPasword(string password)
        {
            int _minimumLength = _settings.MinPasswordLength;
            int _maximumLength = int.MaxValue;
            var isValid = false;

            await Task.Run(() =>
            {
                if (password.Any(char.IsUpper) && password.Any(char.IsLower) && password.Any(char.IsDigit) && password.Any(char.IsLetter) && (password.Any(char.IsSymbol) || password.Any(char.IsPunctuation)) && password.Length >= _minimumLength && password.Length <= _maximumLength)
                    isValid = true;
            });

            return isValid;
        }

        public async Task<bool> IsValidPin(string pin)
        {

            string inputValue = pin;
            if (!(inputValue.All(char.IsDigit)) || IsSameDigit(inputValue) || IsSequentialDigit(inputValue) || (inputValue.Length != _maxPinLength))
                return false;

            return true;

        }

        private bool IsSameDigit(string numbers)
        {
            char[] characters = numbers.ToCharArray();
            int sameDigitCounter = 0;
            for (int i = 0; i < characters.Length; i++)
            {
                if (characters[0] == characters[i])
                {
                    sameDigitCounter += 1;
                }
            }

            return sameDigitCounter == 4 ? true : false;
        }

        private bool IsSequentialDigit(string numbers)
        {
            int sequenceCounter = 0;
            char[] characters = numbers.ToCharArray();
            for (int i = 0; i < characters.Length; i++)
            {
                if (i < (characters.Length - 1))
                {
                    if ((characters[i] - characters[i + 1] == 1) || (characters[i] - characters[i + 1] == -1))
                        sequenceCounter += 1;
                }
            }

            if (sequenceCounter == (characters.Length - 1))
                return true;

            return false;
        }

        public async Task<string> IsValidDOB(string DOB)
        {
            var response = String.Empty;
            var todayDate = DateTime.Now.Date;
            var DateOfBirth = Convert.ToDateTime(DOB);

            var Compare = DateTime.Compare(todayDate, DateOfBirth);
            if (Compare <= 0)
            {
                return ResponseCodes.INVALID_DOB_RANGE;
            }

            var currentYear = todayDate.Year;
            var DOBYear = DateOfBirth.Year;

            var minYear = currentYear - _settings.MinimumAgeLimit;
            if (!(minYear >= DOBYear))
            {
                return ResponseCodes.INVALID_DOB_AGE_LIMIT;
            }

            return response;
        }
    }
}

