using Nha_Tro.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity; 
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nha_Tro.Controllers
{
    public class HomeController : Controller
    {
        private PhongTroDbContext db = new PhongTroDbContext();

        public ActionResult Index()
        {
            var phongList = db.PhongTros
                .Include(p => p.HinhAnhPhongTros)
                .ToList();

            return View(phongList); // KHÔNG ép buộc đăng nhập ở đây
        }

    }
}
