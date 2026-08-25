using CNPM;
using NUnit.Framework;
using System;

namespace UnitTestThemMonAn
{
    [TestFixture]
    public class FoodValidatorTests
    {
        private FoodValidator validator;

        [SetUp]
        public void Setup()
        {
            validator = new FoodValidator();
        }

        // ======================
        // TÊN MÓN ĂN
        // ======================

        [Test]
        [Description("TC1_MA – Tên món hợp lệ")]
        public void TC01_MA_TenMon_Valid()
        {
            Assert.That(
                validator.ValidateTenMon("Bánh tráng xì ke"),
                Is.True);
        }

        [Test]
        [Description("TC1_MA – Tên món hợp lệ dạng khác (phở bò)")]
        public void TC01b_MA_TenMon_ValidPhoBo()
        {
            Assert.That(
                validator.ValidateTenMon("phở bò"),
                Is.True);
        }

        [Test]
        [Description("TC2_MA – Để trống tên món → báo lỗi")]
        public void TC02_MA_TenMon_Empty()
        {
            Assert.That(
                validator.ValidateTenMon(string.Empty),
                Is.False);
        }

        [Test]
        [Description("TC4_MA – Tên món chứa ký tự đặc biệt → báo lỗi")]
        public void TC04_MA_TenMon_ContainsSpecialChar()
        {
            Assert.That(
                validator.ValidateTenMon("M! xào"),
                Is.False);
        }

        [Test]
        [Description("TC5_MA – Tên món bắt đầu bằng số → báo lỗi")]
        public void TC05_MA_TenMon_StartsWithNumber()
        {
            Assert.That(
                validator.ValidateTenMon("312Banh Trang"),
                Is.False);
        }

        [Test]
        [Description("TC6_MA – Tên món 1 ký tự (biên dưới hợp lệ, BVA)")]
        public void TC06_MA_TenMon_1Char_BVA()
        {
            Assert.That(
                validator.ValidateTenMon("t"),
                Is.True);
        }

        [Test]
        [Description("TC7_MA – Tên món đúng 50 ký tự (biên trên hợp lệ, BVA)")]
        public void TC07_MA_TenMon_50Chars_BVA()
        {
            string name = new string('a', 50);
            Assert.That(
                validator.ValidateTenMon(name),
                Is.True);
        }

        [Test]
        [Description("TC8_MA – Tên món 51 ký tự (trên biên, BVA)")]
        public void TC08_MA_TenMon_51Chars_BVA()
        {
            string name = new string('a', 51);
            Assert.That(
                validator.ValidateTenMon(name),
                Is.False);
        }

        // ======================
        // GIÁ BÁN
        // ======================

        [Test]
        [Description("TC1_GiaMA – Giá hợp lệ (40000)")]
        public void TC01_Gia_Valid()
        {
            Assert.That(
                validator.ValidateGia(40000),
                Is.True);
        }

        [Test]
        [Description("TC2_GiaMA – Giá âm → báo lỗi")]
        public void TC02_Gia_Negative()
        {
            Assert.That(
                validator.ValidateGia(-10),
                Is.False);
        }

        [Test]
        [Description("TC3_GiaMA – Giá là số thực → báo lỗi")]
        public void TC03_Gia_Decimal()
        {
            Assert.That(
                validator.ValidateGiaString("20000.5"),
                Is.False);
        }

        [Test]
        [Description("TC4_GiaMA – Để trống giá → báo lỗi")]
        public void TC04_Gia_Empty()
        {
            Assert.That(
                validator.ValidateGiaString(string.Empty),
                Is.False);
        }

        [Test]
        [Description("TC5_GiaMA – Giá = 0 (biên hợp lệ, BVA)")]
        public void TC05_Gia_Zero_BVA()
        {
            Assert.That(
                validator.ValidateGia(0),
                Is.True);
        }

        [Test]
        [Description("TC6_GiaMA – Giá = -1 (biên không hợp lệ, BVA)")]
        public void TC06_Gia_MinusOne_BVA()
        {
            Assert.That(
                validator.ValidateGia(-1),
                Is.False);
        }

        // ======================
        // SỐ LƯỢNG TỒN KHO
        // ======================

        [Test]
        [Description("TC1_SLTK – Số lượng hợp lệ (100)")]
        public void TC01_SoLuong_Valid()
        {
            Assert.That(
                validator.ValidateSoLuong(100),
                Is.True);
        }

        [Test]
        [Description("TC2_SLTK – Số lượng âm → báo lỗi")]
        public void TC02_SoLuong_Negative()
        {
            Assert.That(
                validator.ValidateSoLuong(-5),
                Is.False);
        }

        [Test]
        [Description("TC3_SLTK – Số lượng là số thực → báo lỗi")]
        public void TC03_SoLuong_Decimal()
        {
            Assert.That(
                validator.ValidateSoLuong(2.5m),
                Is.False);
        }

        [Test]
        [Description("TC5_SLTK – Số lượng = 0 (biên hợp lệ, BVA)")]
        public void TC05_SoLuong_Zero_BVA()
        {
            Assert.That(
                validator.ValidateSoLuong(0),
                Is.True);
        }

        [Test]
        [Description("TC6_SLTK – Số lượng = -1 (biên không hợp lệ, BVA)")]
        public void TC06_SoLuong_MinusOne_BVA()
        {
            Assert.That(
                validator.ValidateSoLuong(-1),
                Is.False);
        }

        // ======================
        // DANH MỤC
        // ======================

        [Test]
        [Description("TC1_DM – Chọn danh mục từ list")]
        public void TC01_DanhMuc_Valid()
        {
            Assert.That(
                validator.ValidateDanhMuc("Ăn vặt"),
                Is.True);
        }

        [Test]
        [Description("TC2_DM – Để trống danh mục → báo lỗi")]
        public void TC02_DanhMuc_Empty()
        {
            Assert.That(
                validator.ValidateDanhMuc(string.Empty),
                Is.False);
        }

        // ======================
        // ẢNH MÓN ĂN
        // ======================

        [Test]
        [Description("TC1_UA – Ảnh hợp lệ (.jpg)")]
        public void TC01_Anh_ValidJpg()
        {
            Assert.That(
                validator.ValidateAnhMon("mon_an.jpg"),
                Is.True);
        }

        [Test]
        [Description("TC1_UA – Ảnh hợp lệ (.png)")]
        public void TC01b_Anh_ValidPng()
        {
            Assert.That(
                validator.ValidateAnhMon("anh.png"),
                Is.True);
        }

        [Test]
        [Description("TC2_UA – Ảnh không hợp lệ (.txt) → báo lỗi")]
        public void TC02_Anh_InvalidTxt()
        {
            Assert.That(
                validator.ValidateAnhMon("file.txt"),
                Is.False);
        }

        [Test]
        [Description("TC2_UA – Ảnh không hợp lệ (.docx) → báo lỗi")]
        public void TC02b_Anh_InvalidDocx()
        {
            Assert.That(
                validator.ValidateAnhMon("file.docx"),
                Is.False);
        }

        // ======================
        // MÔ TẢ CHI TIẾT
        // ======================

        [Test]
        [Description("TC1_MT – Mô tả thông thường hợp lệ")]
        public void TC01_MoTa_Valid()
        {
            Assert.That(
                validator.ValidateMoTa("Phở tái nạm thơm ngon"),
                Is.True);
        }

        [Test]
        [Description("TC2_MT – Để trống mô tả → báo lỗi")]
        public void TC02_MoTa_Empty()
        {
            Assert.That(
                validator.ValidateMoTa(string.Empty),
                Is.False);
        }

        [Test]
        [Description("TC3_MT – Mô tả chỉ toàn ký tự đặc biệt → báo lỗi")]
        public void TC03_MoTa_OnlySpecialChars()
        {
            Assert.That(
                validator.ValidateMoTa("!#$%%%"),
                Is.False);
        }

        // ======================
        // TỔNG THỂ THÊM MÓN ĂN
        // ======================

        [Test]
        [Description("TC1_MA (tổng thể) – Thêm món ăn đầy đủ thông tin hợp lệ")]
        public void TC_ThemMonAn_AllValid_Success()
        {
            bool tenMon = validator.ValidateTenMon("Bánh tráng xì ke");
            bool gia = validator.ValidateGia(15000);
            bool soLuong = validator.ValidateSoLuong(50);
            bool danhMuc = validator.ValidateDanhMuc("Ăn vặt");
            bool moTa = validator.ValidateMoTa("Bánh tráng giòn ăn kèm sốt me");

            Assert.That(tenMon && gia && soLuong && danhMuc && moTa, Is.True);
        }
    }
}