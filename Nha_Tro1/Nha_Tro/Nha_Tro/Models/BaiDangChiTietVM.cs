using System;

namespace Nha_Tro.Models.ViewModels
{
    public class BaiDangChiTietVM
    {
        public int IdBaiDang { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayDang { get; set; }
        public string TenNguoiDang { get; set; }
        public string TenPhongTro { get; internal set; }
        public string TrangThai { get; set; }
        public string AnhPhongTro { get; set; }

    }

}
