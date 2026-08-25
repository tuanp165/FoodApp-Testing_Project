using CNPM;
using NUnit.Framework;
using System;

namespace UnitTestSuaThongTin
{
    [TestFixture]
    public class ProfileValidatorTests
    {
        private ProfileValidator validator;

        [SetUp]
        public void Setup()
        {
            validator = new ProfileValidator();
        }

        // ======================
        // HỌ TÊN
        // ======================

        [Test]
        [Description("TC_NAME.1 – Họ tên hợp lệ có dấu tiếng Việt")]
        public void TC01_ST_Name_ValidWithAccent()
        {
            Assert.That(
                validator.ValidateName("Nguyễn Văn An"),
                Is.True);
        }

        [Test]
        [Description("TC_NAME.2 – Họ tên hợp lệ không dấu")]
        public void TC02_ST_Name_ValidNoAccent()
        {
            Assert.That(
                validator.ValidateName("Nguyen Van An"),
                Is.True);
        }

        [Test]
        [Description("TC_NAME.3 – Họ tên nhiều từ có khoảng trắng giữa các từ")]
        public void TC03_ST_Name_MultipleWords()
        {
            Assert.That(
                validator.ValidateName("Lê Thị Bích Ngọc"),
                Is.True);
        }

        [Test]
        [Description("TC_NAME.4 – Bỏ trống họ tên → báo lỗi")]
        public void TC04_ST_Name_Empty()
        {
            Assert.That(
                validator.ValidateName(string.Empty),
                Is.False);
        }

        [Test]
        [Description("TC_NAME.5 – Họ tên chứa ký tự số → từ chối")]
        public void TC05_ST_Name_ContainsNumber()
        {
            Assert.That(
                validator.ValidateName("Tuấn123"),
                Is.False);
        }

        [Test]
        [Description("TC_NAME.6 – Họ tên chứa ký tự đặc biệt → từ chối")]
        public void TC06_ST_Name_ContainsSpecialChar()
        {
            Assert.That(
                validator.ValidateName("An@#!"),
                Is.False);
        }

        [Test]
        [Description("TC_NAME.7 – Họ tên chỉ có khoảng trắng → từ chối")]
        public void TC07_ST_Name_OnlySpace()
        {
            Assert.That(
                validator.ValidateName("   "),
                Is.False);
        }

        [Test]
        [Description("TC_NAME.9 – Họ tên đúng 1 ký tự (biên dưới tối thiểu, BVA)")]
        public void TC09_ST_Name_1Char_BVA()
        {
            Assert.That(
                validator.ValidateName("A"),
                Is.True);
        }

        [Test]
        [Description("TC_NAME.10 – Họ tên đúng 100 ký tự (biên trên hợp lệ, BVA)")]
        public void TC10_ST_Name_100Chars_BVA()
        {
            string name = new string('A', 100);
            Assert.That(
                validator.ValidateName(name),
                Is.True);
        }

        [Test]
        [Description("TC_NAME.11 – Họ tên vượt quá 100 ký tự (trên biên, BVA)")]
        public void TC11_ST_Name_101Chars_BVA()
        {
            string name = new string('A', 101);
            Assert.That(
                validator.ValidateName(name),
                Is.False);
        }

        // ======================
        // SỐ ĐIỆN THOẠI
        // ======================

        [Test]
        [Description("TC_SDT.12 – SĐT hợp lệ 10 số đầu 09x")]
        public void TC12_ST_Phone_Valid_09x()
        {
            Assert.That(
                validator.ValidatePhone("0901234567"),
                Is.True);
        }

        [Test]
        [Description("TC_SDT.13 – SĐT hợp lệ đầu 03x")]
        public void TC13_ST_Phone_Valid_03x()
        {
            Assert.That(
                validator.ValidatePhone("0312345678"),
                Is.True);
        }

        [Test]
        [Description("TC_SDT.14 – SĐT hợp lệ đầu 07x")]
        public void TC14_ST_Phone_Valid_07x()
        {
            Assert.That(
                validator.ValidatePhone("0712345678"),
                Is.True);
        }

        [Test]
        [Description("TC_SDT.15 – Bỏ trống SĐT → báo lỗi")]
        public void TC15_ST_Phone_Empty()
        {
            Assert.That(
                validator.ValidatePhone(string.Empty),
                Is.False);
        }

        [Test]
        [Description("TC_SDT.16 – SĐT ít hơn 10 số → báo lỗi")]
        public void TC16_ST_Phone_LessThan10Digits()
        {
            Assert.That(
                validator.ValidatePhone("09012345"),
                Is.False);
        }

        [Test]
        [Description("TC_SDT.18 – SĐT chứa chữ cái → báo lỗi")]
        public void TC18_ST_Phone_ContainsLetter()
        {
            Assert.That(
                validator.ValidatePhone("090abc1234"),
                Is.False);
        }

        [Test]
        [Description("TC_SDT.22 – SĐT đúng 10 số (biên dưới hợp lệ, BVA)")]
        public void TC22_ST_Phone_Exactly10Digits_BVA()
        {
            Assert.That(
                validator.ValidatePhone("0901234567"),
                Is.True);
        }

        [Test]
        [Description("TC_SDT.23 – SĐT 9 số (dưới biên dưới, BVA)")]
        public void TC23_ST_Phone_9Digits_BVA()
        {
            Assert.That(
                validator.ValidatePhone("090123456"),
                Is.False);
        }

        // ======================
        // EMAIL
        // ======================

        [Test]
        [Description("TC_EMAIL.25 – Email hợp lệ")]
        public void TC25_ST_Email_Valid()
        {
            Assert.That(
                validator.ValidateEmail("user@gmail.com"),
                Is.True);
        }

        [Test]
        [Description("TC_EMAIL.28 – Bỏ trống email → báo lỗi")]
        public void TC28_ST_Email_Empty()
        {
            Assert.That(
                validator.ValidateEmail(string.Empty),
                Is.False);
        }

        [Test]
        [Description("TC_EMAIL.29 – Email thiếu @ → báo lỗi")]
        public void TC29_ST_Email_MissingAt()
        {
            Assert.That(
                validator.ValidateEmail("usergmail.com"),
                Is.False);
        }

        [Test]
        [Description("TC_EMAIL.30 – Email thiếu domain → báo lỗi")]
        public void TC30_ST_Email_MissingDomain()
        {
            Assert.That(
                validator.ValidateEmail("user@"),
                Is.False);
        }

        [Test]
        [Description("TC_EMAIL.35 – Email vượt 254 ký tự → báo lỗi (BVA)")]
        public void TC35_ST_Email_Over254Chars_BVA()
        {
            // 242 ký tự 'a' + "@gmail.com" (10) = 252... dùng 245 để chắc chắn > 254
            string longEmail = new string('a', 245) + "@gmail.com";
            Assert.That(
                validator.ValidateEmail(longEmail),
                Is.False);
        }

        [Test]
        [Description("TC_EMAIL.36 – Email 1 ký tự trước @ (biên dưới)")]
        public void TC36_ST_Email_1CharBeforeAt()
        {
            Assert.That(
                validator.ValidateEmail("a@gmail.com"),
                Is.True);
        }

        // ======================
        // NGÀY SINH
        // ======================

        [Test]
        [Description("TC_DATE.37 – Ngày sinh hợp lệ người trưởng thành")]
        public void TC37_ST_BirthDay_Valid()
        {
            Assert.That(
                validator.ValidateBirthDay(new DateTime(2005, 2, 7)),
                Is.True);
        }

        [Test]
        [Description("TC_DATE.38 – Ngày 29/02 năm nhuận hợp lệ")]
        public void TC38_ST_BirthDay_LeapYear()
        {
            Assert.That(
                validator.ValidateBirthDay(new DateTime(2000, 2, 29)),
                Is.True);
        }

        [Test]
        [Description("TC_DATE.41 – Bỏ trống ngày sinh (không bắt buộc) → chấp nhận")]
        public void TC41_ST_BirthDay_Null_Optional()
        {
            Assert.That(
                validator.ValidateBirthDay(null),
                Is.True);
        }

        [Test]
        [Description("TC_DATE.42 – Ngày sinh trong tương lai → báo lỗi")]
        public void TC42_ST_BirthDay_FutureDate()
        {
            Assert.That(
                validator.ValidateBirthDay(new DateTime(2099, 1, 1)),
                Is.False);
        }

        [Test]
        [Description("TC_DATE.47 – Ngày sinh trước năm 1900 → báo lỗi")]
        public void TC47_ST_BirthDay_Before1900()
        {
            Assert.That(
                validator.ValidateBirthDay(new DateTime(1899, 1, 1)),
                Is.False);
        }
    }
}