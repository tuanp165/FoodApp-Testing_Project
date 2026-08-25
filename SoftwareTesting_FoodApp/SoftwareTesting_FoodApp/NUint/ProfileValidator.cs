using System;
using System.Text.RegularExpressions;

namespace CNPM
{
    public class ProfileValidator
    {
        // Họ tên: bắt buộc, chỉ chữ cái + dấu tiếng Việt + khoảng trắng, 1–100 ký tự
        public bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (name.Length > 100) return false;
            return Regex.IsMatch(name, @"^[\p{L}\s]+$");
        }

        // SĐT: đúng 10 hoặc 11 số, bắt đầu bằng 0
        public bool ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            string cleaned = phone.Trim().Replace(" ", "").Replace("-", "");
            return Regex.IsMatch(cleaned, @"^0\d{9,10}$");
        }

        // Email: định dạng RFC cơ bản, tối đa 254 ký tự
        public bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string trimmed = email.Trim();
            if (trimmed.Length > 254) return false;
            return Regex.IsMatch(trimmed, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Ngày sinh: không bắt buộc (null được chấp nhận),
        // nếu nhập thì không được trong tương lai và không trước năm 1900
        public bool ValidateBirthDay(DateTime? birthDay)
        {
            if (birthDay == null) return true;
            if (birthDay.Value > DateTime.Today) return false;
            if (birthDay.Value.Year < 1900) return false;
            return true;
        }

        // Địa chỉ: không bắt buộc → luôn chấp nhận
        public bool ValidateAddress(string address)
        {
            return true;
        }
    }
}