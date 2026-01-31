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
    class LoginValidation : ValidationRule
    {
        public System.Collections.ObjectModel.ObservableCollection<string> ExistingLogins { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString();

            if (string.IsNullOrWhiteSpace(input))
            {
                return new ValidationResult(false, "Логин обязателен для заполнения");
            }

            if (input.Length < 5)
            {
                return new ValidationResult(false, "Логин должен содержать минимум 5 символов");
            }

            if (!Regex.IsMatch(input, @"^[a-zA-Z0-9_]+$"))
            {
                return new ValidationResult(false,
                    "Логин может содержать только латинские буквы, цифры и символ подчеркивания (_)");
            }

            if (ExistingLogins != null)
            {
                string inputLower = input.ToLower();

                foreach (string existingLogin in ExistingLogins)
                {
                    if (existingLogin.ToLower() == inputLower)
                    {
                        return new ValidationResult(false, "Такой логин уже существует");
                    }
                }
            }

            return ValidationResult.ValidResult;
        }
    }
}
