using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nha_Tro.Models
{
    public class CartItem
    {
        public int IdPhongTro { get; set; }
        public string TenNhaTro { get; set; }
        public decimal Gia { get; set; }
        public string AnhDaiDien { get; set; }
        public int SoLuong { get; set; } = 1;
    }
}