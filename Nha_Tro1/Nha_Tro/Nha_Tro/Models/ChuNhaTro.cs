using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nha_Tro.Models
{
    public class ChuNhaTro
    {
        [Key]
        [ForeignKey("NguoiDung")]
        public int IDChuNhaTro { get; set; }

        [Required]
        public string GiayPhepKinhDoanh { get; set; }

        public string MaSoThue { get; set; }

        public string STKNganHang { get; set; }

        public string TenNganHang { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }
    }
}