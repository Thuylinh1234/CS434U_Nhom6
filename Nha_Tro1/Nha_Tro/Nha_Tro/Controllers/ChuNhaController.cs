using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nha_Tro.Models;

namespace Nha_Tro.Controllers
{
    public class ChuNhaController : Controller
    {
        private PhongTroDbContext db = new PhongTroDbContext();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult QuanLyPhong()
        {
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var taiKhoan = Session["TaiKhoan"] as TaiKhoan;

            var danhSachPhong = db.PhongTros
                                  .Where(p => p.IDChuNhaTro == taiKhoan.IdTaiKhoan)
                                  .ToList();

            return View(danhSachPhong);
        }
        public ActionResult ThemPhong()
        {
            if (Session["TaiKhoan"] == null)
                return RedirectToAction("Login", "TaiKhoan");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemPhong(PhongTro model, HttpPostedFileBase UploadHinh)
        {
            if (ModelState.IsValid)
            {
                if (UploadHinh != null && UploadHinh.ContentLength > 0)
                {
                    string fileName = Path.GetFileNameWithoutExtension(UploadHinh.FileName);
                    string extension = Path.GetExtension(UploadHinh.FileName);
                    fileName = fileName + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;

                    string path = Path.Combine(Server.MapPath("~/images/"), fileName);
                    UploadHinh.SaveAs(path);

                    model.AnhDaiDien = "/images/" + fileName;
                }

                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;
                model.ConTrong = true;
                model.TrangThai = "Available";

                var chuNha = Session["TaiKhoan"] as TaiKhoan;
                if (chuNha != null)
                {
                    model.IDChuNhaTro = chuNha.IdTaiKhoan;
                }

                db.PhongTros.Add(model);
                db.SaveChanges();

                return RedirectToAction("QuanLyPhong");
            }

            return View(model);
        }
        [HttpGet]
        public ActionResult XoaPhong(int id)
        {
            var phong = db.PhongTros.Find(id);
            if (phong == null)
            {
                return HttpNotFound("Không tìm thấy phòng.");
            }

            if (!string.IsNullOrEmpty(phong.AnhDaiDien))
            {
                string path = Server.MapPath(phong.AnhDaiDien);
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }

            var hinhAnhs = db.HinhAnhPhongTros.Where(h => h.IDPhongTro == id).ToList();
            foreach (var ha in hinhAnhs)
            {
                if (!string.IsNullOrEmpty(ha.UrlHinhAnh))
                {
                    string path = Server.MapPath(ha.UrlHinhAnh);
                    if (System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                    }
                }
                db.HinhAnhPhongTros.Remove(ha);
            }

            db.PhongTros.Remove(phong);
            db.SaveChanges();

            TempData["Success"] = "Đã xóa phòng trọ thành công.";
            return RedirectToAction("QuanLyPhong");
        }
        [HttpGet]
        public ActionResult SuaPhong(int id)
        {
            var phong = db.PhongTros.Find(id);
            if (phong == null)
            {
                return HttpNotFound("Không tìm thấy phòng trọ.");
            }

            return View(phong);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaPhong(PhongTro model, HttpPostedFileBase fileAnh)
        {
            if (ModelState.IsValid)
            {
                var phong = db.PhongTros.Find(model.IdPhongTro);
                if (phong == null)
                {
                    return HttpNotFound("Không tìm thấy phòng trọ.");
                }

                phong.TenNhaTro = model.TenNhaTro;
                phong.DiaChiDayDu = model.DiaChiDayDu;
                phong.Gia = model.Gia;
                phong.DienTich = model.DienTich;
                phong.MoTa = model.MoTa;
                phong.TrangThai = model.TrangThai;

                if (fileAnh != null && fileAnh.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(fileAnh.FileName);
                    string path = Path.Combine(Server.MapPath("~/Content/Images/"), fileName);
                    fileAnh.SaveAs(path);

                    phong.AnhDaiDien = fileName;
                }

                db.SaveChanges();

                TempData["Success"] = "Đã cập nhật thông tin phòng trọ.";
                return RedirectToAction("QuanLyPhong");
            }

            return View(model);
        }
        public ActionResult QuanLyBaiDang()
        {
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var taiKhoan = Session["TaiKhoan"] as TaiKhoan;
            int idChuNha = taiKhoan.IdTaiKhoan;

            var baiDangs = db.BaiDang
                             .Include(b => b.PhongTro) 
                             .Where(b => b.IDChuNhaTro == idChuNha)
                             .OrderByDescending(b => b.NgayTao) 
                             .ToList();

            return View(baiDangs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemBaiDang(BaiDang model)
        {
            var taiKhoan = Session["TaiKhoan"] as TaiKhoan;
            if (taiKhoan == null)
                return RedirectToAction("Login", "TaiKhoan");

            if (ModelState.IsValid)
            {
                model.IDChuNhaTro = taiKhoan.IdTaiKhoan;

                model.NgayTao = DateTime.Now;
                model.NgayCapNhat = DateTime.Now;

                model.TrangThai = "Published";
                model.LuotXem = 0;
                model.LuotThich = 0;

                db.BaiDang.Add(model);
                db.SaveChanges();

                TempData["Success"] = "Thêm bài đăng thành công!";
                return RedirectToAction("QuanLyBaiDang");
            }

            var phongTros = db.PhongTros
                              .Where(p => p.IDChuNhaTro == taiKhoan.IdTaiKhoan)
                              .ToList();
            ViewBag.PhongTroList = new SelectList(phongTros, "IdPhongTro", "TenNhaTro");

            return View(model);
        }

        public ActionResult XoaBaiDang(int id)
        {
            var baiDang = db.BaiDang.Find(id);
            if (baiDang == null)
            {
                return HttpNotFound();
            }

            db.BaiDang.Remove(baiDang);
            db.SaveChanges();

            TempData["Message"] = "Xóa bài đăng thành công!";
            return RedirectToAction("QuanLyBaiDang");
        }
        [HttpGet]
        public ActionResult SuaBaiDang(int id)
        {
            var baiDang = db.BaiDang.Find(id);
            if (baiDang == null)
                return HttpNotFound();

            ViewBag.PhongTroList = new SelectList(db.PhongTros.ToList(), "IdPhongTro", "TenNhaTro", baiDang.IDPhongTro);
            return View(baiDang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaBaiDang(BaiDang baiDang)
        {
            if (ModelState.IsValid)
            {
                var baiDangInDb = db.BaiDang.FirstOrDefault(x => x.IDBaiDang == baiDang.IDBaiDang);
                if (baiDangInDb == null)
                    return HttpNotFound();

                // Cập nhật từng trường
                baiDangInDb.TieuDe = baiDang.TieuDe;
                baiDangInDb.NoiDung = baiDang.NoiDung;
                baiDangInDb.TrangThai = baiDang.TrangThai;
                baiDangInDb.IDPhongTro = baiDang.IDPhongTro;
                baiDangInDb.NgayCapNhat = DateTime.Now;

                db.SaveChanges();
                TempData["Message"] = "Cập nhật bài đăng thành công!";
                return RedirectToAction("QuanLyBaiDang");
            }

            // Nếu lỗi, nạp lại danh sách phòng trọ
            ViewBag.PhongTroList = new SelectList(db.PhongTros.ToList(), "IdPhongTro", "TenNhaTro", baiDang.IDPhongTro);
            return View(baiDang);
        }


    }
}
