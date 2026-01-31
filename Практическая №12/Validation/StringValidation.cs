using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Практическая__12.Validation
{
    class StringValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString();

            if (string.IsNullOrWhiteSpace(input))
            {
                return new ValidationResult(false, "Имя обязательно для заполнения");
            }

            if (Regex.IsMatch(input, @"\d"))
            {
                return new ValidationResult(false, "Имя не должно содержать цифры");
            }

            return ValidationResult.ValidResult;
        }
    }
}
