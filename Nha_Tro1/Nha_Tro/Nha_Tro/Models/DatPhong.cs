using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nha_Tro.Models
{
    [Table("DatPhong")]
    public class DatPhong
    {
        [Key]
        public int IdDatPhong { get; set; }

        [Required]
        public int IDThanhVien { get; set; }

        [ForeignKey("IDThanhVien")]
        public virtual ThanhVien ThanhVien { get; set; }

        [Required]
        public int IDPhongTro { get; set; }

        [ForeignKey("IDPhongTro")]
        public virtual PhongTro PhongTro { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Required]
        public DateTime NgayCheckIn { get; set; }

        public DateTime? NgayCheckOut { get; set; }

        public int SoNguoi { get; set; } = 1;

        [MaxLength(20)]
        public string TrangThai { get; set; } = "Pending";

        [MaxLength(500)]
        public string GhiChu { get; set; }

        [Column(TypeName = "decimal")]
        public decimal PhiCoc { get; set; } = 0;

        [MaxLength(50)]
        public string MaXacNhan { get; set; }

        [MaxLength(500)]
        public string LyDoHuy { get; set; }
    }
}
