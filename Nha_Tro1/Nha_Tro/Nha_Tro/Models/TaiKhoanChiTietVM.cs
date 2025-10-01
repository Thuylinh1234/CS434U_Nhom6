using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nha_Tro.Models.ViewModels
{
    public class TaiKhoanChiTietVM
    {
        public TaiKhoan TaiKhoan { get; set; }
        public NguoiDung NguoiDung { get; set; }
    }
}
