using CNPM;
using NUnit.Framework;
using System;

namespace UnitTestSuaMonAn
{
    [TestFixture]
    public class EditFoodValidatorTests
    {
        private EditFoodValidator validator;

        [SetUp]
        public void Setup()
        {
            validator = new EditFoodValidator();
        }

        // ======================
        // TÊN MÓN ĂN
        // ======================

        [Test]
        [Description("TC_EDIT_01 – Cập nhật tên món ăn hợp lệ")]
        public void TC01_Edit_TenMon_Valid()
        {
            Assert.That(
                validator.ValidateTenMon("Cơm sườn xào chua ngọt"),
                Is.True);
        }

        [Test]
        [Description("TC_EDIT_02 – Bỏ trống tên món ăn → báo lỗi")]
        public void TC02_Edit_TenMon_Empty()
        {
            Assert.That(
                validator.ValidateTenMon(string.Empty),
                Is.False);
        }

        [Test]
        [Description("TC_EDIT_03 – Tên món chứa ký tự đặc biệt (@, #, !) → báo lỗi")]
        public void TC03_Edit_TenMon_ContainsSpecialChar()
        {
            Assert.That(
                validator.ValidateTenMon("Cơm sườn @#!"),
                Is.False);
        }

        [Test]
        [Description("TC_EDIT_04 – Tên món vượt quá 255 ký tự → báo lỗi (BVA)")]
        public void TC04_Edit_TenMon_Over255Chars_BVA()
        {
            string longName = new string('a', 256);
            Assert.That(
                validator.ValidateTenMon(longName),
                Is.False);
        }

        [Test]
        [Description("TC_EDIT_04 – Tên món đúng 255 ký tự (biên trên hợp lệ, BVA)")]
        public void TC04b_Edit_TenMon_Exactly255Chars_BVA()
        {
            string name = new string('a', 255);
            Assert.That(
                validator.ValidateTenMon(name),
                Is.True);
        }

        // ======================
        // GIÁ BÁN
        // ======================

        [Test]
        [Description("TC_EDIT_05 – Cập nhật giá bán hợp lệ (45000)")]
        public void TC05_Edit_Gia_Valid()
        {
            Assert.That(
                validator.ValidateGia(45000),
                Is.True);
        }

        [Test]
        [Description("TC_EDIT_06 – Bỏ trống giá bán → báo lỗi")]
        public void TC06_Edit_Gia_Empty()
        {
            Assert.That(
                validator.ValidateGiaString(string.Empty),
                Is.False);
        }

        [Test]
        [Description("TC_EDIT_07 – Giá bán là số âm → báo lỗi")]
        public void TC07_Edit_Gia_Negative()
        {
            Assert.That(
                validator.ValidateGia(-15000),
                Is.False);
        }

        [Test]
        [Description("TC_EDIT_07 – Giá = 0 (không hợp lệ trong chức năng sửa, BVA)")]
        public void TC07b_Edit_Gia_Zero_BVA()
        {
            Assert.That(
                validator.ValidateGia(0),
                Is.False);
        }

        [Test]
        [Description("TC_EDIT_08 – Giá chứa chữ cái → báo lỗi định dạng")]
        public void TC08_Edit_Gia_ContainsLetter()
        {
            Assert.That(
                validator.ValidateGiaString("Bốn mươi ngàn"),
                Is.False);
        }

        // ======================
        // ẢNH MÓN ĂN
        // ======================

        [Test]
        [Description("TC_EDIT_09 – Upload ảnh hợp lệ (.jpg < 2MB)")]
        public void TC09_Edit_Anh_ValidJpgUnder2MB()
        {
            bool formatOk = validator.ValidateAnhMon("mon_an.jpg");
            bool sizeOk = validator.ValidateAnhSize(1 * 1024 * 1024); // 1MB
            Assert.That(formatOk && sizeOk, Is.True);
        }

        [Test]
        [Description("TC_EDIT_09 – Ảnh đúng 2MB (biên trên hợp lệ, BVA)")]
        public void TC09b_Edit_Anh_Exactly2MB_BVA()
        {
            long sizeBytes = 2L * 1024 * 1024;
            Assert.That(
                validator.ValidateAnhSize(sizeBytes),
                Is.True);
        }

        [Test]
        [Description("TC_EDIT_10 – Upload file .pdf → báo lỗi")]
        public void TC10_Edit_Anh_InvalidPdf()
        {
            Assert.That(
                validator.ValidateAnhMon("tailieu.pdf"),
                Is.False);
        }

        [Test]
        [Description("TC_EDIT_10 – Upload file .docx → báo lỗi")]
        public void TC10b_Edit_Anh_InvalidDocx()
        {
            Assert.That(
                validator.ValidateAnhMon("file.docx"),
                Is.False);
        }

        [Test]
        [Description("TC_EDIT_11 – Ảnh > 2MB → báo lỗi dung lượng")]
        public void TC11_Edit_Anh_Over2MB()
        {
            long sizeBytes = 11L * 1024 * 1024; // 11MB
            Assert.That(
                validator.ValidateAnhSize(sizeBytes),
                Is.False);
        }

        // ======================
        // MÔ TẢ
        // ======================

        [Test]
        [Description("TC_EDIT_12 – Cập nhật mô tả thông thường")]
        public void TC12_Edit_MoTa_Valid()
        {
            Assert.That(
                validator.ValidateMoTa("Món ăn kèm canh và salad"),
                Is.True);
        }

        [Test]
        [Description("TC_EDIT_12 – Mô tả null (không thay đổi) → không lỗi")]
        public void TC12b_Edit_MoTa_Null()
        {
            Assert.That(
                validator.ValidateMoTa(null),
                Is.True);
        }

        // ======================
        // TỔNG THỂ SỬA MÓN ĂN
        // ======================

        [Test]
        [Description("TC_EDIT_01 + TC_EDIT_05 (tổng thể) – Chỉnh sửa hợp lệ thành công")]
        public void TC_SuaMonAn_AllValid_Success()
        {
            bool tenMon = validator.ValidateTenMon("Cơm sườn xào chua ngọt");
            bool gia = validator.ValidateGia(45000);
            bool moTa = validator.ValidateMoTa("Cơm sườn thơm ngon đậm đà");

            Assert.That(tenMon && gia && moTa, Is.True);
        }

        [Test]
        [Description("TC_EDIT_13 – Không thay đổi gì và bấm Lưu → không lỗi")]
        public void TC13_Edit_NoChange_NoError()
        {
            bool tenMon = validator.ValidateTenMon("Cơm sườn");
            bool gia = validator.ValidateGia(35000);
            Assert.That(tenMon && gia, Is.True);
        }
    }
}