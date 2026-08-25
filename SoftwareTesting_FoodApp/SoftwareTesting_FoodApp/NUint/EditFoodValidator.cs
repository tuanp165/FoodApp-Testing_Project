using System;
using System.Text.RegularExpressions;
using System.IO;

namespace CNPM
{
    public class EditFoodValidator
    {
        // Tên món: bắt buộc, tối đa 255 ký tự, không chứa ký tự đặc biệt (@, #, !)
        public bool ValidateTenMon(string tenMon)
        {
            if (string.IsNullOrWhiteSpace(tenMon)) return false;
            if (tenMon.Length > 255) return false;
            return !Regex.IsMatch(tenMon, @"[^a-zA-Z0-9\s\u00C0-\u024F\u1E00-\u1EFF]");
        }

        // Giá bán: số nguyên > 0 (chức năng sửa không cho phép giá = 0)
        public bool ValidateGia(decimal gia)
        {
            return gia > 0;
        }

        // Giá dạng chuỗi: phải là số nguyên dương
        public bool ValidateGiaString(string giaStr)
        {
            if (string.IsNullOrWhiteSpace(giaStr)) return false;
            if (!decimal.TryParse(giaStr, out decimal gia)) return false;
            return gia > 0 && gia == Math.Floor(gia);
        }

        // Định dạng ảnh: chỉ jpg, jpeg, png; null/empty được chấp nhận (không đổi ảnh)
        public bool ValidateAnhMon(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return true;
            string ext = Path.GetExtension(fileName).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
        }

        // Kích thước ảnh: không vượt 2MB
        public bool ValidateAnhSize(long fileSizeBytes)
        {
            const long MaxSize = 2L * 1024 * 1024; // 2 MB
            return fileSizeBytes <= MaxSize;
        }

        // Mô tả: không bắt buộc; null hoặc bất kỳ chuỗi nào đều chấp nhận
        public bool ValidateMoTa(string moTa)
        {
            return true;
        }
    }
}