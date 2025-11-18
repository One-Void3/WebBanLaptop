using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Web_Ban_Laptop.Controllers
{
    public class HomeController : Controller
    {
        QL_LapTopEntities1 db = new QL_LapTopEntities1();
        public ActionResult TrangChu()
        {
            return View();
        }


    }
}