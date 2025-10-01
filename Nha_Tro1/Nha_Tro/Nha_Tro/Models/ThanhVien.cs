using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nha_Tro.Models
{
    public class ThanhVien
    {
        [Key]
        [ForeignKey("NguoiDung")]
        public int IDThanhVien { get; set; }

        public string NgheNghiep { get; set; }
        public string SoThich { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }
    }
}