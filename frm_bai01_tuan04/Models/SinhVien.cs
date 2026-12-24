using System;
using System.Collections.Generic;
using System.Text;

namespace bai01_tuan04.Models
{
    public class SinhVien
    {
        public int Id { get; set; }
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "";
        public double DiemTB { get; set; }

        // ===== Khóa ngoại (Foreign Key) trỏ tới Khoa =====
        public int KhoaId { get; set; }
        public Khoa? Khoa { get; set; }
    }
}