using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using dawalens.ErrorHandling;

namespace dawalens.Helpers
{
    public class InputValidator
    {
        public static ApiError? ValidateControllerInput(string input)
        {
             if (string.IsNullOrWhiteSpace(input))
            {
                return new ApiError
                {
                    Code = "INVALID_INPUT",
                    Message = "Drug name is empty."
                };
            }

            if (input.Length > 20 || !Regex.IsMatch(input, "^[a-zA-Z]+$"))
            {
                return new ApiError
                {
                    Code = "INVALID_INPUT",
                    Message = "Drug name must only contain letters (A-Z) and be no more than 20 characters long."
                };
            }

            return null;
        }

        public static bool IsEmailVaild(string emailInput)
        {
            if (string.IsNullOrWhiteSpace(emailInput))
                return false;

            string pattern = "^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$";
            return Regex.IsMatch(emailInput, pattern, RegexOptions.IgnoreCase);
        }
    }
}