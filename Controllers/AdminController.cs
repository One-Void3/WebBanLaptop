using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Web_Ban_Laptop.Controllers
{
    
    // AdminController sinh ra để làm giao diện cho Admin quản lý hệ thống
    public class AdminController : Controller
    {
        // GET: Admin
        QL_LapTopEntities1 db = new QL_LapTopEntities1();
        public ActionResult TrangChu()
        {
            //if (Session["VaiTro"]?.ToString() != "Admin")
            //    return RedirectToAction("Login", "Account");
            var users = db.tblNguoiDungs.ToList();
            return View(users);
        }
        public ActionResult TimNguoiDungTheoTen(string Ten)
        {
            var users = db.tblNguoiDungs.Where(u=>u.HoTen.ToLower().Contains(Ten.ToLower())).ToList();
            return View("TrangChu",users);
        }

       
    }
}