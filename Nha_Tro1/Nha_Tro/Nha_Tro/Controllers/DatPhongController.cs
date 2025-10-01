using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nha_Tro.Models;

namespace Nha_Tro.Controllers
{
    public class DatPhongController : Controller
    {
        private PhongTroDbContext db = new PhongTroDbContext();

        public ActionResult ChonPhong()
{
    if (Session["User"] == null)
        return RedirectToAction("Login", "TaiKhoan");

    var dsPhong = db.PhongTros.ToList();
    return View(dsPhong); 
}


        public ActionResult Dat(int idPhong)
        {
            var phong = db.PhongTros.Find(idPhong);
            if (phong == null) return HttpNotFound();
            return View(phong); 
        }


        [HttpPost]
        public ActionResult Dat(int idPhong, DateTime ngayCheckIn, DateTime ngayCheckOut, int soNguoi, string ghiChu)
        {
            if (Session["User"] == null)
                return RedirectToAction("Login", "Taikhoan");
            var user = Session["User"].ToString();
            var taiKhoan = db.TaiKhoans.FirstOrDefault(t => t.Username == user);

            var nguoiDung = db.NguoiDungs.FirstOrDefault(nd => nd.IdTaiKhoan == taiKhoan.IdTaiKhoan);
            if (nguoiDung == null || nguoiDung.ThanhVien == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin thành viên.";
                return RedirectToAction("Index", "Home");
            }

            var tv = nguoiDung.ThanhVien;


            var dat = new DatPhong
            {
                IDThanhVien = tv.IDThanhVien,
                IDPhongTro = idPhong,
                NgayCheckIn = ngayCheckIn,
                NgayCheckOut = ngayCheckOut,
                SoNguoi = soNguoi,
                GhiChu = ghiChu,
                TrangThai = "Pending",
                PhiCoc = 500000,
                MaXacNhan = Guid.NewGuid().ToString().Substring(0, 10).ToUpper()
            };

            try
            {
                db.DatPhongs.Add(dat);
                db.SaveChanges();
                TempData["Success"] = "Đặt phòng thành công!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.InnerException?.Message ?? ex.Message;
                return View("Error");
            }
        }
        public ActionResult XacNhan()
        {
            var gioHang = Session["Cart"] as List<PhongTro>;
            if (gioHang == null || !gioHang.Any())
            {
                TempData["Error"] = "Bạn chưa chọn phòng nào!";
                return RedirectToAction("Index", "GioHang");
            }
          
            Session["Cart"] = null;
            TempData["Success"] = "Đặt phòng thành công!";

            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public ActionResult DatNhieuPhong(int[] selectedIds)
        {
            if (selectedIds == null || selectedIds.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một phòng để đặt.";
                return RedirectToAction("Index", "GioHang");
            }

            Session["SelectedRooms"] = selectedIds;

            return RedirectToAction("XacNhanDat", "DatPhong");
        }

    }
}
