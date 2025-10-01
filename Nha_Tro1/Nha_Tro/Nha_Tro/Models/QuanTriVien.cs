using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nha_Tro.Models
{
    public class QuanTriVien
    {
        [Key]
        [ForeignKey("NguoiDung")]
        public int IDQuanTriVien { get; set; }

        [Required]
        public string ChucVu { get; set; }

        public string PhanQuyen { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }
    }
}