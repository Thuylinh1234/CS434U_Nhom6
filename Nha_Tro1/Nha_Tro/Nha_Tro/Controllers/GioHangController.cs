using Nha_Tro.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nha_Tro.Controllers
{
    public class GioHangController : Controller
    {
        private PhongTroDbContext db = new PhongTroDbContext();
       public ActionResult Index()
        {
            var gioHang = Session["Cart"] as List<CartItem>;
            if (gioHang == null)
                gioHang = new List<CartItem>();

            return View(gioHang);
        }

        public ActionResult Them(int id)
        {
            var phong = db.PhongTros.Find(id);
            if (phong == null)
            {
                return HttpNotFound();
            }

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();

            var existing = cart.FirstOrDefault(x => x.IdPhongTro == id);
            if (existing == null)
            {
                cart.Add(new CartItem
                {
                    IdPhongTro = phong.IdPhongTro,
                    TenNhaTro = phong.TenNhaTro,
                    Gia = phong.Gia,
                    AnhDaiDien = phong.AnhDaiDien
                });
            }

            Session["Cart"] = cart;
            TempData["Success"] = "Đã thêm vào giỏ hàng!";
            return RedirectToAction("Index", "PhongTro");
        }
    }
}