using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nha_Tro.Models
{
    public class NguoiDung
    {
        [Key]
        [ForeignKey("TaiKhoan")] 
        public int IdTaiKhoan { get; set; }

        public virtual TaiKhoan TaiKhoan { get; set; }

        [Required]
        public string HoTen { get; set; }

        [Required]
        [Phone]
        public string SDT { get; set; }

        public string GioiTinh { get; set; }

        public string DiaChi { get; set; }

        public DateTime? NgaySinh { get; set; }

        public string CCCD { get; set; }

        public string AnhDaiDien { get; set; }

        public virtual ThanhVien ThanhVien { get; set; }
        public virtual ChuNhaTro ChuNhaTro { get; set; }
        public virtual QuanTriVien QuanTriVien { get; set; }
    }
}
