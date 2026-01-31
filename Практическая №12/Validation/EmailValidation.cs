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
    using System.Globalization;
    using System.Text.RegularExpressions;
    using System.Windows.Controls;

    public class EmailValidation : ValidationRule
    {
        public System.Collections.ObjectModel.ObservableCollection<string> ExistingEmails { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString().Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                return new ValidationResult(false, "Email обязателен для заполнения");
            }

            if (!input.Contains("@"))
            {
                return new ValidationResult(false, "Email должен содержать символ @");
            }

            if (input.Count(c => c == '@') > 1)
            {
                return new ValidationResult(false, "Email должен содержать только один символ @");
            }

            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            if (!Regex.IsMatch(input, emailPattern))
            {
                return new ValidationResult(false, "Введите корректный email адрес");
            }

            if (ExistingEmails != null)
            {
                string inputLower = input.ToLower();

                foreach (string existingEmail in ExistingEmails)
                {
                    if (existingEmail.ToLower() == inputLower)
                    {
                        return new ValidationResult(false, "Этот email уже зарегистрирован");
                    }
                }
            }

            return ValidationResult.ValidResult;
        }
    }
}
