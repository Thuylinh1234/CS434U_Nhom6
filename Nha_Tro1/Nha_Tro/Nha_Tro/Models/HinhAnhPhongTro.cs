using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nha_Tro.Models
{
    public class HinhAnhPhongTro
    {
        [Key]
        public int IDHinhAnh { get; set; }
        public int IDPhongTro { get; set; }
        public string UrlHinhAnh { get; set; }
        public virtual PhongTro PhongTro { get; set; }
    }
}