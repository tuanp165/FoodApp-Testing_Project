using CNPM;
using NUnit.Framework;
using System;

namespace UnitTestDangKy
{
    [TestFixture]
    public class RegisterValidatorTests
    {
        private RegisterValidator validator;

        [SetUp]
        public void Setup()
        {
            validator = new RegisterValidator();
        }

        // ======================
        // HỌ TÊN
        // ======================

        [Test]
        [Description("TC01_DK – Nhập họ tên hợp lệ không dấu")]
        public void TC01_DK_Name_Valid()
        {
            Assert.That(
                validator.ValidateName("Nguyen Van A"),
                Is.True);
        }

        [Test]
        [Description("TC02_DK – Nhập họ tên có dấu tiếng Việt")]
        public void TC02_DK_Name_ValidWithAccent()
        {
            Assert.That(
                validator.ValidateName("Nguyễn Văn An"),
                Is.True);
        }

        [Test]
        [Description("TC03_DK – Để trống họ tên → báo lỗi")]
        public void TC03_DK_Name_Empty()
        {
            Assert.That(
                validator.ValidateName(""),
                Is.False);
        }

        [Test]
        [Description("TC04_DK – Họ tên chỉ có khoảng trắng → báo lỗi")]
        public void TC04_DK_Name_OnlySpace()
        {
            Assert.That(
                validator.ValidateName("     "),
                Is.False);
        }

        [Test]
        [Description("TC05_DK – Họ tên chứa ký tự số → báo lỗi")]
        public void TC05_DK_Name_ContainsNumber()
        {
            Assert.That(
                validator.ValidateName("Nguyen123"),
                Is.False);
        }

        [Test]
        [Description("TC06_DK – Họ tên chứa ký tự đặc biệt → báo lỗi")]
        public void TC06_DK_Name_ContainsSpecialChar()
        {
            Assert.That(
                validator.ValidateName("An@#!"),
                Is.False);
        }

        // ======================
        // SỐ ĐIỆN THOẠI
        // ======================

        [Test]
        [Description("TC07_DK – SĐT hợp lệ 10 số bắt đầu 09x")]
        public void TC07_DK_Phone_Valid10Digits_09x()
        {
            Assert.That(
                validator.ValidatePhone("0901234567"),
                Is.True);
        }

        [Test]
        [Description("TC07b_DK – SĐT hợp lệ bắt đầu 03x")]
        public void TC07b_DK_Phone_Valid10Digits_03x()
        {
            Assert.That(
                validator.ValidatePhone("0312345678"),
                Is.True);
        }

        [Test]
        [Description("TC08_DK – SĐT 9 số (biên dưới không hợp lệ)")]
        public void TC08_DK_Phone_9Digits()
        {
            Assert.That(
                validator.ValidatePhone("090123456"),
                Is.False);
        }

        [Test]
        [Description("TC09_DK – SĐT 11 số (trên biên) → báo lỗi")]
        public void TC09_DK_Phone_11Digits()
        {
            Assert.That(
                validator.ValidatePhone("09012345678"),
                Is.False);
        }

        [Test]
        [Description("TC10_DK – SĐT chứa chữ cái → báo lỗi")]
        public void TC10_DK_Phone_ContainsLetter()
        {
            Assert.That(
                validator.ValidatePhone("090abc4567"),
                Is.False);
        }

        [Test]
        [Description("TC10b_DK – Để trống SĐT → báo lỗi")]
        public void TC10b_DK_Phone_Empty()
        {
            Assert.That(
                validator.ValidatePhone(""),
                Is.False);
        }

        // ======================
        // EMAIL
        // ======================

        [Test]
        [Description("TC014_DK – Email hợp lệ @gmail.com")]
        public void TC014_DK_Email_ValidGmail()
        {
            Assert.That(
                validator.ValidateEmail("test@gmail.com"),
                Is.True);
        }

        [Test]
        [Description("TC014b_DK – Email hợp lệ dạng subdomain")]
        public void TC014b_DK_Email_ValidSubdomain()
        {
            Assert.That(
                validator.ValidateEmail("user.name@domain.vn"),
                Is.True);
        }

        [Test]
        [Description("TC015_DK – Email thiếu @ → báo lỗi")]
        public void TC015_DK_Email_MissingAt()
        {
            Assert.That(
                validator.ValidateEmail("testgmail.com"),
                Is.False);
        }

        [Test]
        [Description("TC016_DK – Email thiếu domain → báo lỗi")]
        public void TC016_DK_Email_MissingDomain()
        {
            Assert.That(
                validator.ValidateEmail("test@"),
                Is.False);
        }

        [Test]
        [Description("TC017_DK – Để trống email → báo lỗi")]
        public void TC017_DK_Email_Empty()
        {
            Assert.That(
                validator.ValidateEmail(""),
                Is.False);
        }

        // ======================
        // MẬT KHẨU
        // ======================

        [Test]
        [Description("TC020_DK – Mật khẩu hợp lệ >= 3 ký tự")]
        public void TC020_DK_Password_Valid()
        {
            Assert.That(
                validator.ValidatePassword("Abc@123"),
                Is.True);
        }

        [Test]
        [Description("TC021_DK – Mật khẩu đúng 3 ký tự (biên dưới hợp lệ)")]
        public void TC021_DK_Password_3Chars()
        {
            Assert.That(
                validator.ValidatePassword("Abc"),
                Is.True);
        }

        [Test]
        [Description("TC022_DK – Mật khẩu 2 ký tự (dưới biên) → báo lỗi")]
        public void TC022_DK_Password_2Chars()
        {
            Assert.That(
                validator.ValidatePassword("Ab"),
                Is.False);
        }

        [Test]
        [Description("TC023_DK – Để trống mật khẩu → báo lỗi")]
        public void TC023_DK_Password_Empty()
        {
            Assert.That(
                validator.ValidatePassword(""),
                Is.False);
        }

        // ======================
        // NGÀY SINH
        // ======================

        [Test]
        [Description("TC027_DK – Ngày sinh hợp lệ trong quá khứ")]
        public void TC027_DK_Birthday_Valid()
        {
            Assert.That(
                validator.ValidateBirthDay(new DateTime(2005, 3, 26)),
                Is.True);
        }

        [Test]
        [Description("TC028_DK – Ngày sinh là ngày mai → báo lỗi")]
        public void TC028_DK_Birthday_FutureDate()
        {
            Assert.That(
                validator.ValidateBirthDay(DateTime.Today.AddDays(1)),
                Is.False);
        }
    }
}