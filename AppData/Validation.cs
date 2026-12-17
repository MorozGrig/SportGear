using System.Globalization;
using System.Text.RegularExpressions;

namespace SportGear.AppData
{
    /// <summary>
    /// Вспомогательные методы валидации полей ввода
    /// </summary>
    public static class Validation
    {
        public static bool IsEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$");
        }

        public static bool IsPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            var digits = Regex.Replace(phone, @"[^\d]", "");
            // 10-15 цифр (формат РФ/международный)
            return digits.Length >= 10 && digits.Length <= 15;
        }

        public static bool IsFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return false;
            return Regex.IsMatch(fullName.Trim(),
                @"^[А-Яа-яЁёA-Za-z]+(?:[-' ][А-Яа-яЁёA-Za-z]+)*$")
                && fullName.Trim().Length >= 3;
        }

        public static bool TryDecimal(string text, out decimal value,
            decimal min = decimal.MinValue, decimal max = decimal.MaxValue)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(text)) return false;
            text = text.Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.Number,
                    CultureInfo.InvariantCulture, out value)) return false;
            return value >= min && value <= max;
        }
    }
}
