using System;
using System.Text.RegularExpressions;

namespace CNPM
{
    public class RegisterValidator
    {
        // Họ tên: không rỗng, không chứa số hoặc ký tự đặc biệt
        public bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            // Cho phép chữ cái Latin, tiếng Việt có dấu và khoảng trắng
            return Regex.IsMatch(name, @"^[\p{L}\s]+$");
        }

        // SĐT Việt Nam: đúng 10 chữ số, bắt đầu bằng 0
        public bool ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            return Regex.IsMatch(phone.Trim(), @"^0\d{9}$");
        }

        // Email: định dạng RFC cơ bản (không giới hạn nhà cung cấp)
        public bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Mật khẩu: tối thiểu 3 ký tự
        public bool ValidatePassword(string password)
        {
            return !string.IsNullOrEmpty(password)
                   && password.Length >= 3;
        }

        // Ngày sinh: không được là ngày trong tương lai
        public bool ValidateBirthDay(DateTime birthday)
        {
            return birthday <= DateTime.Today;
        }
    }
}