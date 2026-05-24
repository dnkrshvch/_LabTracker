using System.Text.RegularExpressions;

namespace FP6RegularExpressionsAndValidationWPF.Services
{
    public class ValidationService
    {
        public string ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "The field first and last name cannot be empty!";
            }

            if (!Regex.IsMatch(name, @"^[A-Za-zA-Яа-яЁё\s-]{2,50}$")) // латиница или кириллица, дефис, длина 2-50
            {
                return  "Enter your correct first and last name!";
            }
            return null;
        }

        public string ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return "The field Phone Number cannot be empty!";
            }

            if (!Regex.IsMatch(phone, @"^\+?\d{10,15}$")) // необязательный +, от 10-15 цифр
            {
                return "Please enter a valid phone number.!";
            }
            return null;
        }

        public string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return "The field Email cannot be empty!";
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) // требует text@text.text
            {
                return "Enter a valid email address!";
            }
            return null;
        }

        public string ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return "The field Password cannot be empty!";
            }

            if (!Regex.IsMatch(password, @"^(?=.*[A-Z])(?=.*\d).{8,20}$")) // 1 загл.буква, 1 цифру, длинна 8-20 символов
            {
                return "The password must be at least 8 characters long and contain numbers and capital letters!";
            }
            return null;
        }

        public string ValidateConfirm(string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                return "Passwords do not match!";
            }
            return null;
        }
    }
}

