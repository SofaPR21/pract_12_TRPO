using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Практическая__12.Validation
{
    using System.Globalization;
    using System.Text.RegularExpressions;
    using System.Windows.Controls;

    public class PasswordValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();

            if (string.IsNullOrWhiteSpace(input))
            {
                return new ValidationResult(false, "Пароль обязателен для заполнения");
            }

            if (input.Length < 8)
            {
                return new ValidationResult(false, "Пароль должен содержать минимум 8 символов");
            }

            if (!Regex.IsMatch(input, @"\d"))
            {
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну цифру");
            }

            if (!Regex.IsMatch(input, @"[A-ZА-ЯЁ]"))
            {
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну заглавную букву");
            }

            if (!Regex.IsMatch(input, @"[a-zа-яё]"))
            {
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну строчную букву");
            }

            if (!Regex.IsMatch(input, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
            {
                return new ValidationResult(false, "Пароль должен содержать хотя бы один специальный символ (!@#$%^&* и т.д.)");
            }

            if (input.Contains(" "))
            {
                return new ValidationResult(false, "Пароль не должен содержать пробелов");
            }

            return ValidationResult.ValidResult;
        }
    }
}
