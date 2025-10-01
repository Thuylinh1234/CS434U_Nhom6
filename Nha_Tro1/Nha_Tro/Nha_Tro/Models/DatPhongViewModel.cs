using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nha_Tro.Models
{
    public class DatPhongViewModel
    {
        public int IDPhongTro { get; set; }
        public DateTime NgayCheckIn { get; set; }
        public DateTime? NgayCheckOut { get; set; }
        public int SoNguoi { get; set; }
        public string GhiChu { get; set; }
    }
}