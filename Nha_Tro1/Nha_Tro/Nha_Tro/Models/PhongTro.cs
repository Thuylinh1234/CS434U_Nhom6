using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nha_Tro.Models
{
    public class PhongTro
    {
        [Key]
        public int IdPhongTro { get; set; }

        [Required]
        public int IDChuNhaTro { get; set; }

        [ForeignKey("IDChuNhaTro")]
        public virtual ChuNhaTro ChuNhaTro { get; set; }

        [Required]
        public string TenNhaTro { get; set; }

        public string MoTa { get; set; }

        [Required]
        public decimal Gia { get; set; }

        [Required]
        public decimal DienTich { get; set; }

        public int SoNguoiToiDa { get; set; }

        public string SoPhong { get; set; }

        [Required]
        public string DiaChiDayDu { get; set; }

        [Required]
        public string TinhThanh { get; set; }

        [Required]
        public string QuanHuyen { get; set; }

        public string PhuongXa { get; set; }

        public string TrangThai { get; set; }

        public bool ConTrong { get; set; }

        public DateTime NgayTao { get; set; }

        public DateTime NgayCapNhat { get; set; }
        public virtual ICollection<HinhAnhPhongTro> HinhAnhPhongTros { get; set; }
        public string AnhDaiDien { get; set; }

    }
}
