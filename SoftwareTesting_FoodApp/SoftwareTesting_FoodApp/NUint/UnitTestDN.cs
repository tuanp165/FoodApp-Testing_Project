using CNPM;
using NUnit.Framework;
using System;
using System.Text.RegularExpressions;

namespace NUnitTest_DangNhap
{
    public class AccountValidator
    {
        public bool ValidateEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            return Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@gmail\.com$");
        }

        public bool ValidatePhone(string sdt)
        {
            if (string.IsNullOrEmpty(sdt)) return false;
            return Regex.IsMatch(sdt, @"^\d{10}$");
        }

        public bool ValidatePassword(string matkhau)
        {
            if (string.IsNullOrEmpty(matkhau)) return false;
            return matkhau.Length >= 3;
        }
    }

    [TestFixture]
    public class UnitTestDN
    {
        private AccountValidator _validator;

        [SetUp]
        public void Setup()
        {
            _validator = new AccountValidator();
        }

        // --- 3 TEST CASE CHO EMAIL ---
        [Test]
        public void ValidateEmail_ValidFormat_ReturnsTrue()
        {
            bool result = _validator.ValidateEmail("user@gmail.com");
            Assert.That(result, Is.True);
        }

        [Test]
        public void ValidateEmail_MissingAt_ReturnsFalse()
        {
            bool result = _validator.ValidateEmail("usergmail.com");
            Assert.That(result, Is.False);
        }

        [Test]
        public void ValidateEmail_EmptyString_ReturnsFalse()
        {
            bool result = _validator.ValidateEmail("");
            Assert.That(result, Is.False);
        }

        // --- 3 TEST CASE CHO SỐ ĐIỆN THOẠI ---
        [Test]
        public void ValidatePhone_Valid10Digits_ReturnsTrue()
        {
            bool result = _validator.ValidatePhone("0901234567");
            Assert.That(result, Is.True);
        }

        [Test]
        public void ValidatePhone_9Digits_ReturnsFalse()
        {
            bool result = _validator.ValidatePhone("090123456");
            Assert.That(result, Is.False);
        }

        [Test]
        public void ValidatePhone_ContainsLetter_ReturnsFalse()
        {
            bool result = _validator.ValidatePhone("090abc4567");
            Assert.That(result, Is.False);
        }

        // --- 2 TEST CASE CHO MẬT KHẨU ---
        [Test]
        public void ValidatePassword_MinLength3_ReturnsTrue()
        {
            bool result = _validator.ValidatePassword("Abc");
            Assert.That(result, Is.True);
        }

        [Test]
        public void ValidatePassword_Length2_ReturnsFalse()
        {
            bool result = _validator.ValidatePassword("Ab");
            Assert.That(result, Is.False);
        }
    }
}