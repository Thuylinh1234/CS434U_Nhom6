using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nha_Tro.Models
{
    public class TaiKhoan
    {
        [Key]
        public int IdTaiKhoan { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(64)]
        public string Password { get; set; }

        [Required]
        public string LoaiTaiKhoan { get; set; }

        public DateTime? NgayTao { get; set; }

        public string TrangThai { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public DateTime? LastLogin { get; set; }

        
        public virtual NguoiDung NguoiDung { get; set; }
    }
}
