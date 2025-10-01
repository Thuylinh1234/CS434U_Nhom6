using System;
using System.Linq;
using System.Web.Mvc;
using Nha_Tro.Models;

namespace Nha_Tro.Controllers
{
    public class TaiKhoanController : Controller
    {
        private PhongTroDbContext db = new PhongTroDbContext();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Email, string Phone, string Password)
        {
            TaiKhoan user = null;

            if (!string.IsNullOrEmpty(Email))
            {
                user = db.TaiKhoans.FirstOrDefault(u => u.Email == Email && u.Password == Password);
            }
            else if (!string.IsNullOrEmpty(Phone))
            {
                var nguoiDung = db.NguoiDungs.FirstOrDefault(u => u.SDT == Phone);
                if (nguoiDung != null)
                {
                    user = db.TaiKhoans.FirstOrDefault(u => u.IdTaiKhoan == nguoiDung.IdTaiKhoan && u.Password == Password);
                }
            }

            if (user != null)
            {
                Session["User"] = user.Username;
                Session["Email"] = user.Email;
                Session["IDTaiKhoan"] = user.IdTaiKhoan;
                Session["LoaiTaiKhoan"] = user.LoaiTaiKhoan;
                Session["TaiKhoan"] = user; 

                if (user.LoaiTaiKhoan == "ChuNhaTro")
                {
                    return RedirectToAction("Index", "ChuNha");
                }
                if (user.LoaiTaiKhoan == "QuanTriVien")
                {
                    return RedirectToAction("Index", "QuanTriVien");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }


            ViewBag.Error = "Email hoặc SĐT hoặc mật khẩu không đúng.";
            return View();
        }

        public ActionResult LoginWithGoogle()
        {
            Session["User"] = "google_user@gmail.com";
            return RedirectToAction("Index", "Home");
        }

        public ActionResult LoginWithApple()
        {
            Session["User"] = "apple_user@icloud.com";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Taikhoan");
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string FullName, string Email, string Phone, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            if (db.TaiKhoans.Any(t => t.Email == Email) || db.NguoiDungs.Any(n => n.SDT == Phone))
            {
                ViewBag.Error = "Email hoặc số điện thoại đã tồn tại.";
                return View();
            }

            var taiKhoan = new TaiKhoan
            {
                Username = Email.Split('@')[0],
                Email = Email,
                Password = Password,
                LoaiTaiKhoan = "ThanhVien",
                TrangThai = "Active",
                NgayTao = DateTime.Now
            };

            db.TaiKhoans.Add(taiKhoan);
            db.SaveChanges();

            var nguoiDung = new NguoiDung
            {
                IdTaiKhoan = taiKhoan.IdTaiKhoan,
                HoTen = FullName,
                SDT = Phone
            };

            db.NguoiDungs.Add(nguoiDung);
            db.SaveChanges();

            Session["User"] = taiKhoan.Username;
            return RedirectToAction("Login");
        }

        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string Email)
        {
            if (db.TaiKhoans.Any(x => x.Email == Email))
            {
                ViewBag.Message = "Mật khẩu đã được gửi về email của bạn.";
            }
            else
            {
                ViewBag.Error = "Email không tồn tại trong hệ thống.";
            }

            return View();
        }

        [HttpGet]
        public ActionResult TaiKhoanCaNhan()
        {
            if (Session["IDTaiKhoan"] == null)
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            int idTaiKhoan = (int)Session["IDTaiKhoan"];
            var nguoiDung = db.NguoiDungs.FirstOrDefault(nd => nd.IdTaiKhoan == idTaiKhoan);

            if (nguoiDung == null)
            {
                return HttpNotFound();
            }

            return View(nguoiDung);
        }

        [HttpPost]
        public ActionResult TaiKhoanCaNhan(NguoiDung model)
        {
            if (!ModelState.IsValid) return View(model);

            var nguoiDung = db.NguoiDungs.Find(model.IdTaiKhoan);
            if (nguoiDung == null) return HttpNotFound();

            nguoiDung.HoTen = model.HoTen;
            nguoiDung.SDT = model.SDT;
            nguoiDung.DiaChi = model.DiaChi;
            nguoiDung.GioiTinh = model.GioiTinh;
            nguoiDung.NgaySinh = model.NgaySinh;
            nguoiDung.CCCD = model.CCCD;

            db.SaveChanges();

            TempData["Success"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("TaiKhoanCaNhan");
        }

        [HttpGet]
        public ActionResult DoiMatKhau()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            string email = Session["Email"]?.ToString();

            if (string.IsNullOrEmpty(email))
            {
                TempData["Loi"] = "Bạn chưa đăng nhập.";
                return RedirectToAction("Login", "Taikhoan");
            }

            var taiKhoan = db.TaiKhoans.FirstOrDefault(t => t.Email == email);

            if (taiKhoan == null)
            {
                TempData["Loi"] = "Không tìm thấy tài khoản.";
                return RedirectToAction("Login", "Taikhoan");
            }

            if (taiKhoan.Password != matKhauCu)
            {
                TempData["Loi"] = "Mật khẩu cũ không đúng.";
                return View();
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                TempData["Loi"] = "Mật khẩu mới không trùng khớp.";
                return View();
            }

            taiKhoan.Password = matKhauMoi;
            db.SaveChanges();

            TempData["ThongBao"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("TaiKhoanCaNhan");
        }
    }
}
