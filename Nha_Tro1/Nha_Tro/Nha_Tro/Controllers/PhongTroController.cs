using System;
using System.Linq;
using System.Web.Mvc;
using Nha_Tro.Models;

namespace Nha_Tro.Controllers
{
    public class PhongTroController : Controller
    {
        private PhongTroDbContext db = new PhongTroDbContext();

        public ActionResult TimPhong(string diaChi = "", string tinhThanh = "", decimal? maxGia = null)
        {
            var phongTros = db.PhongTros.Where(p => p.ConTrong == true);

            if (!string.IsNullOrEmpty(diaChi))
                phongTros = phongTros.Where(p => p.DiaChiDayDu.Contains(diaChi));

            if (!string.IsNullOrEmpty(tinhThanh))
                phongTros = phongTros.Where(p => p.TinhThanh.Contains(tinhThanh));

            if (maxGia.HasValue)
                phongTros = phongTros.Where(p => p.Gia <= maxGia.Value);

            return View(phongTros.ToList());
        }

        public ActionResult Details(int id)
        {
            var phong = db.PhongTros.Find(id);
            if (phong == null)
                return HttpNotFound();

            var hinhAnhs = db.HinhAnhPhongTros.Where(h => h.IDPhongTro == id).ToList();
            ViewBag.HinhAnhs = hinhAnhs;

            return View(phong);
        }

        public ActionResult Index()
        {
            var danhSachPhong = db.PhongTros.ToList();
            return View(danhSachPhong);
        }

        public ActionResult QuanLyPhong()
        {
            if (Session["IDTaiKhoan"] == null || Session["LoaiTaiKhoan"].ToString() != "ChuTro")
                return RedirectToAction("Login", "TaiKhoan");

            int idChuTro = Convert.ToInt32(Session["IDTaiKhoan"]);

            var danhSachPhong = db.PhongTros
                                  .Where(p => p.IDChuNhaTro == idChuTro)
                                  .ToList();

            return View(danhSachPhong);
        }
    }
}
