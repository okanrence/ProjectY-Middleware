using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.Services
{
    public class Validators : IValidators
    {

        readonly SystemSettings _settings;
        const int _maxPinLength = 4;
        public Validators(IOptions<SystemSettings> settingsProvider)
        {
            _settings = settingsProvider.Value;
        }
        public async Task<bool> IsValidPaswordAsync(string password)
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

        public async Task<bool> IsValidPinAsync(string pin)
        {
            var isValid = true;
            await Task.Run(() =>
            {

                if (!(pin.All(char.IsDigit)) || IsSameDigit(pin) || IsSequentialDigit(pin) || (pin.Length != _maxPinLength))
                    isValid = false;
            });

            return isValid;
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

            return sameDigitCounter == 4;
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

        public async Task<bool> IsValidDobAsync(DateTime? DOB)
        {
            var currentYear = DateTime.Now.Year;
            var DOBYear = DOB.Value.Year;
            var isValid = true;
            await Task.Run(() =>
            {

                var minYear = currentYear - _settings.MinimumAgeLimit;
                if (!(minYear >= DOBYear))
                {
                    isValid = false;
                }
            });
            return isValid;
        }
    }
}

