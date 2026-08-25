using System;
using System.Text.RegularExpressions;
using System.IO;

namespace CNPM
{
    public class FoodValidator
    {
        // Tên món ăn: bắt buộc, tối đa 50 ký tự, chỉ chữ + số + khoảng trắng,
        // không bắt đầu bằng số, không chứa ký tự đặc biệt
        public bool ValidateTenMon(string tenMon)
        {
            if (string.IsNullOrWhiteSpace(tenMon)) return false;
            if (tenMon.Length > 50) return false;
            if (!Regex.IsMatch(tenMon, @"^[\p{L}0-9\s]+$")) return false;
            if (Regex.IsMatch(tenMon.Trim(), @"^\d")) return false;
            return true;
        }

        // Giá: số nguyên >= 0 (biên hợp lệ = 0)
        public bool ValidateGia(decimal gia)
        {
            return gia >= 0;
        }

        // Giá dạng chuỗi: phải là số nguyên không âm, không chấp nhận số thực
        public bool ValidateGiaString(string giaStr)
        {
            if (string.IsNullOrWhiteSpace(giaStr)) return false;
            if (!decimal.TryParse(giaStr, out decimal gia)) return false;
            if (gia != Math.Floor(gia)) return false;
            return gia >= 0;
        }

        // Số lượng tồn kho: số nguyên >= 0
        public bool ValidateSoLuong(decimal soLuong)
        {
            return soLuong >= 0 && soLuong == Math.Floor(soLuong);
        }

        // Danh mục: bắt buộc chọn
        public bool ValidateDanhMuc(string danhMuc)
        {
            return !string.IsNullOrWhiteSpace(danhMuc);
        }

        // Định dạng ảnh: chỉ jpg, jpeg, png; null/empty được chấp nhận (không upload)
        public bool ValidateAnhMon(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return true;
            string ext = Path.GetExtension(fileName).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
        }

        // Mô tả: bắt buộc, không được chỉ gồm ký tự đặc biệt
        public bool ValidateMoTa(string moTa)
        {
            if (string.IsNullOrWhiteSpace(moTa)) return false;
            return Regex.IsMatch(moTa, @"[\p{L}0-9]");
        }
    }
}