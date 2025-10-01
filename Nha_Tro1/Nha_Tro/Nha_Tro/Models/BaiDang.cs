using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nha_Tro.Models
{
    public class BaiDang
    {
        [Key]
        public int IDBaiDang { get; set; }

        [Required]
        [ForeignKey("ChuNhaTro")]
        public int IDChuNhaTro { get; set; }

        [Required]
        [ForeignKey("PhongTro")]
        public int IDPhongTro { get; set; }

        [Required]
        [StringLength(200)]
        public string TieuDe { get; set; }

        [Required]
        public string NoiDung { get; set; }

        public DateTime? NgayTao { get; set; } = DateTime.Now;

        public DateTime? NgayCapNhat { get; set; }

        public DateTime? NgayHetHan { get; set; }

        [StringLength(50)]
        public string TrangThai { get; set; } = "Published";

        public int? LuotXem { get; set; } = 0;

        public int? LuotThich { get; set; } = 0;

        public virtual PhongTro PhongTro { get; set; }
        public virtual ChuNhaTro ChuNhaTro { get; set; }
    }
}
