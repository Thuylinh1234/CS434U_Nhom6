using Nha_Tro.Models;
using Nha_Tro.Models.ViewModels;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Nha_Tro.Controllers
{
    public class QuanTriVienController : Controller
    {
        private readonly PhongTroDbContext db = new PhongTroDbContext();

        // ===================== TRANG CHỦ =====================
        public ActionResult Index()
        {
            return View();
        }

        // ===================== QUẢN LÝ TÀI KHOẢN =====================

        public ActionResult QuanLyTaiKhoan(string loaiTaiKhoan = "TatCa")
        {
            var taiKhoans = db.TaiKhoans.AsQueryable();

            if (!string.IsNullOrEmpty(loaiTaiKhoan) && loaiTaiKhoan != "TatCa")
            {
                taiKhoans = taiKhoans.Where(t => t.LoaiTaiKhoan == loaiTaiKhoan);
            }

            var listVM = taiKhoans.ToList().Select(tk => new TaiKhoanChiTietVM
            {
                TaiKhoan = tk,
                NguoiDung = db.NguoiDungs.FirstOrDefault(n => n.IdTaiKhoan == tk.IdTaiKhoan)
            }).ToList();

            ViewBag.LoaiTaiKhoan = loaiTaiKhoan;
            return View(listVM);
        }

        public ActionResult ChiTietTaiKhoan(int id)
        {
            var taiKhoan = db.TaiKhoans.Find(id);
            if (taiKhoan == null) return HttpNotFound();

            var nguoiDung = db.NguoiDungs.FirstOrDefault(n => n.IdTaiKhoan == id);

            var viewModel = new TaiKhoanChiTietVM
            {
                TaiKhoan = taiKhoan,
                NguoiDung = nguoiDung
            };

            return View(viewModel);
        }

        public ActionResult VoHieuHoa(int id)
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return HttpNotFound();

            tk.TrangThai = "Inactive";
            db.SaveChanges();
            TempData["Success"] = "Đã vô hiệu hóa tài khoản.";
            return RedirectToAction("QuanLyTaiKhoan");
        }

        public ActionResult KichHoat(int id)
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return HttpNotFound();

            tk.TrangThai = "Active";
            db.SaveChanges();
            TempData["Success"] = "Tài khoản đã được kích hoạt lại.";
            return RedirectToAction("QuanLyTaiKhoan");
        }

        public ActionResult SuaLoaiTaiKhoan(int id)
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return HttpNotFound();

            ViewBag.LoaiTaiKhoan = new SelectList(new[] { "ThanhVien", "ChuNhaTro", "QuanTriVien" }, tk.LoaiTaiKhoan);
            return View(tk);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaLoaiTaiKhoan(int id, string LoaiTaiKhoan)
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return HttpNotFound();

            var allowedRoles = new[] { "ThanhVien", "ChuNhaTro", "QuanTriVien" };
            if (allowedRoles.Contains(LoaiTaiKhoan))
            {
                tk.LoaiTaiKhoan = LoaiTaiKhoan;
                db.SaveChanges();
                TempData["Success"] = "Đã cập nhật loại tài khoản.";
            }
            else
            {
                TempData["Error"] = "Loại tài khoản không hợp lệ.";
            }

            return RedirectToAction("ChiTietTaiKhoan", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatNhieuTaiKhoan(int[] selectedIds, string newLoaiTaiKhoan)
        {
            if (selectedIds == null || selectedIds.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một tài khoản.";
                return RedirectToAction("QuanLyTaiKhoan");
            }

            var allowedRoles = new[] { "ThanhVien", "ChuNhaTro", "QuanTriVien" };
            if (!allowedRoles.Contains(newLoaiTaiKhoan))
            {
                TempData["Error"] = "Loại tài khoản không hợp lệ.";
                return RedirectToAction("QuanLyTaiKhoan");
            }

            var taiKhoans = db.TaiKhoans.Where(t => selectedIds.Contains(t.IdTaiKhoan)).ToList();
            foreach (var tk in taiKhoans)
            {
                tk.LoaiTaiKhoan = newLoaiTaiKhoan;
            }

            db.SaveChanges();
            TempData["Success"] = $"Đã cập nhật loại tài khoản cho {taiKhoans.Count} tài khoản.";
            return RedirectToAction("QuanLyTaiKhoan");
        }

        // ===================== QUẢN LÝ BÀI ĐĂNG =====================

        public ActionResult QuanLyNoiDung(int? id)
        {
            var danhSachBai = db.BaiDang
            .OrderByDescending(b => b.NgayTao)
            .Select(b => new BaiDangChiTietVM
            {
                IdBaiDang = b.IDBaiDang,
                TieuDe = b.TieuDe,
                NoiDung = b.NoiDung,
                NgayDang = b.NgayTao ?? DateTime.MinValue,
                TenNguoiDang = db.ChuNhaTros
                    .Where(n => n.IDChuNhaTro == b.IDChuNhaTro)
                    .Select(n => n.NguoiDung.HoTen)
                    .FirstOrDefault(),
                TenPhongTro = db.PhongTros
                    .Where(p => p.IdPhongTro == b.IDPhongTro)
                    .Select(p => p.TenNhaTro)
                    .FirstOrDefault(),
                TrangThai = b.TrangThai,
                AnhPhongTro = db.HinhAnhPhongTros
                    .Where(p => p.IDPhongTro == b.IDPhongTro)
                    .Select(p => p.UrlHinhAnh)
                    .FirstOrDefault()
            }).ToList();


            var baiDangChon = id.HasValue ? danhSachBai.FirstOrDefault(b => b.IdBaiDang == id.Value) : null;
            ViewBag.BaiDangChon = baiDangChon;

            return View(danhSachBai);
        }



        [HttpPost]
        public ActionResult XoaBaiDang(int id)
        {
            var bai = db.BaiDang.Find(id);
            if (bai != null)
            {
                db.BaiDang.Remove(bai);
                db.SaveChanges();
            }
            return RedirectToAction("QuanLyNoiDung");
        }

        [HttpPost]
        public ActionResult AnBaiDang(int id)
        {
            var bai = db.BaiDang.Find(id);
            if (bai != null)
            {
                bai.TrangThai = "Blocked";
                db.SaveChanges();
            }
            return RedirectToAction("QuanLyNoiDung", new { id });
        }

        [HttpPost]
        public ActionResult HienBaiDang(int id)
        {
            var bai = db.BaiDang.Find(id);
            if (bai != null)
            {
                bai.TrangThai = "Published";
                db.SaveChanges();
            }
            return RedirectToAction("QuanLyNoiDung", new { id });
        }




    }
}
