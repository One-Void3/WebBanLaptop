using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Ban_Laptop.Models;
using System.IO;
using System.Web.Script.Serialization;

namespace Web_Ban_Laptop.Controllers
{
    
    // AdminController sinh ra để làm giao diện cho Admin quản lý hệ thống
    public class AdminController : Controller
    {
        // GET: Admin
        QL_LapTopEntities1 db = new QL_LapTopEntities1();
       




        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Email, string MatKhau)
        {
            // 1. Kiểm tra Email + Pass (Pass thường)
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email == Email && u.MatKhau == MatKhau);

            // 2. Kiểm tra xem có đúng là Admin không?
            if (user != null)
            {
                if (user.VaiTro == "Admin") // QUAN TRỌNG NHẤT
                {
                    // Đăng nhập thành công -> Lưu Session riêng cho Admin
                    Session["AdminUser"] = user;
                    Session["AdminName"] = user.HoTen;

                    return RedirectToAction("TrangChu"); // Vào trang Dashboard
                }
                else
                {
                    ViewBag.Error = "Tài khoản của bạn không có quyền truy cập trang Quản trị.";
                    return View();
                }
            }
            else
            {
                ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng.";
                return View();
            }
        }

        // Đăng xuất Admin
        public ActionResult Logout()
        {
            Session["AdminUser"] = null;
            Session["AdminName"] = null;
            return RedirectToAction("Login");
        }

        // ================== CÁC TRANG QUẢN LÝ (CẦN BẢO VỆ) ==================

        public ActionResult TrangChu()
        {
            // CHỐT CHẶN BẢO MẬT: Kiểm tra nếu chưa đăng nhập Admin thì đá về trang Login
            if (Session["AdminUser"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            var users = db.tblNguoiDungs.ToList();
            return View(users);
        }
        //================== QUẢN LÝ DANH MỤC SẢN PHẨM ==================
        public ActionResult TrangDanhMucSP()
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var danhMucs = db.tblDanhMucs.ToList();
            return View(danhMucs);
        }

        [HttpPost]
        public ActionResult CreateCategory(string TenDM, string MoTa)
        {
            try
            {
                var newDM = new tblDanhMuc();
                newDM.TenDM = TenDM;
                newDM.MoTa = MoTa;

                db.tblDanhMucs.Add(newDM);
                db.SaveChanges();

                return RedirectToAction("TrangDanhMucSP"); // Load lại trang để thấy danh mục mới
            }
            catch
            {
                // Xử lý lỗi nếu cần
                return RedirectToAction("TrangDanhMucSP");
            }
        }
        // 1. Xử lý SỬA Danh mục
        [HttpPost]
        public ActionResult EditCategory(tblDanhMuc dm)
        {
            try
            {
                var item = db.tblDanhMucs.Find(dm.MaDM);
                if (item != null)
                {
                    item.TenDM = dm.TenDM;
                    item.MoTa = dm.MoTa;
                    db.SaveChanges();
                }
                return RedirectToAction("TrangDanhMucSP");
            }
            catch { return RedirectToAction("TrangDanhMucSP"); }
        }

        // 2. Xử lý XÓA Danh mục
        [HttpPost]
        public ActionResult DeleteCategory(int id)
        {
            try
            {
                var item = db.tblDanhMucs.Find(id);
                if (item != null)
                {
                    db.tblDanhMucs.Remove(item);
                    db.SaveChanges();
                }
                return RedirectToAction("TrangDanhMucSP");
            }
            catch { return RedirectToAction("TrangDanhMucSP"); }
        }
        //================== Kết thúc QUẢN LÝ DANH MỤC SẢN PHẨM ==================
        public ActionResult TimNguoiDungTheoTen(string Ten)
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var users = db.tblNguoiDungs.Where(u => u.HoTen.ToLower().Contains(Ten.ToLower())).ToList();
            return View("TrangChu", users);
        }
        public ActionResult TimDanhMuc(string keyword)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var list = db.tblDanhMucs
                         .Where(x => x.TenDM.ToLower().Contains(keyword.ToLower()))
                         .ToList();

            return View("TrangDanhMucSP", list);
        }
        public ActionResult TimThuongHieu(string keyword)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            var list = db.tblThuongHieux
                         .Where(x => x.TenTH.ToLower().Contains(keyword.ToLower()))
                         .ToList();

            return View("TrangThuongHieu", list);
        }
        //================== QUẢN LÝ THƯƠNG HIỆU SẢN PHẨM ==================
        public ActionResult TrangThuongHieu()
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // 1. Đọc dữ liệu Quốc gia từ file JSON
            string path = Server.MapPath("~/Content/Data/countries.json"); // Đường dẫn file
            if (System.IO.File.Exists(path))
            {
                string jsonContent = System.IO.File.ReadAllText(path);

                // Chuyển JSON thành List<string>
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<string> countries = js.Deserialize<List<string>>(jsonContent);

                ViewBag.ListQuocGia = countries; // Gửi sang View
            }
            else
            {
                ViewBag.ListQuocGia = new List<string>(); // Tránh lỗi null nếu quên tạo file
            }

            // 2. Lấy danh sách thương hiệu như cũ
            var thuonghieu = db.tblThuongHieux.ToList();
            return View(thuonghieu);
        }

        [HttpPost]
        public ActionResult CreateThuongHieu(string TenTH, string MoTa, string QuocGia)
        {
            try
            {
                var newTH = new tblThuongHieu();
                newTH.TenTH = TenTH;
                newTH.QuocGia = QuocGia;
                newTH.MoTa = MoTa;

                db.tblThuongHieux.Add(newTH);
                db.SaveChanges();

                return RedirectToAction("TrangThuongHieu"); // Load lại trang để thấy danh mục mới
            }
            catch
            {
                // Xử lý lỗi nếu cần
                return RedirectToAction("TrangThuongHieu");
            }
        }

        [HttpPost]
        public ActionResult EditThuongHieu(tblThuongHieu th)
        {
            try
            {
                var item = db.tblThuongHieux.Find(th.MaTH);
                if (item != null)
                {
                    item.TenTH = th.TenTH;
                    item.QuocGia = th.QuocGia;
                    item.MoTa = th.MoTa;
                    db.SaveChanges();
                }
                return RedirectToAction("TrangThuongHieu");
            }
            catch { return RedirectToAction("TrangThuongHieu"); }
        }

        [HttpPost]
        public ActionResult DeleteThuongHieu(int id)
        {
            try
            {
                var item = db.tblThuongHieux.Find(id);
                if (item != null)
                {
                    db.tblThuongHieux.Remove(item);
                    db.SaveChanges();
                }
                return RedirectToAction("TrangThuongHieu");
            }
            catch { return RedirectToAction("TrangThuongHieu"); }
        }
        //================== Kết thúc QUẢN LÝ THƯƠNG HIỆU SẢN PHẨM ==================

        //================== QUẢN LÝ DUYỆT SINH VIÊN ==================
        // 1. Xem danh sách chờ duyệt
        public ActionResult DuyetSinhVien()
        {
            var listChoDuyet = db.tblNguoiDungs.Where(u => u.TrangThaiSV == 1).ToList();
            return View(listChoDuyet);
        }

        // 2. Xử lý (Nút Duyệt / Từ chối)
        public ActionResult XuLyDuyet(int id, int status) // status: 2=Duyệt, 3=Từ chối
        {
            var user = db.tblNguoiDungs.Find(id);
            if (user != null)
            {
                user.TrangThaiSV = status;
                db.SaveChanges();
            }
            return RedirectToAction("DuyetSinhVien");
        }
        //================== Kết thúc QUẢN LÝ DUYỆT SINH VIÊN ==================
    }
}