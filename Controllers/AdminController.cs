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
        // ================= QUẢN LÝ NGƯỜI DÙNG ==================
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
        // --- PHẦN MỚI THÊM: TẠO MỚI NGƯỜI DÙNG (POPUP) ---

        // 1. Action mở Popup (GET)
        [HttpGet]
        public ActionResult CreateUser()
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Trả về 1 object rỗng để điền form
            return PartialView("_CreateUserModal", new tblNguoiDung());
        }

        // 2. Action Lưu dữ liệu (POST)
        [HttpPost]
        public ActionResult CreateUser(tblNguoiDung model)
        {
            if (ModelState.IsValid)
            {
                // 1. Check trùng Email
                bool checkEmail = db.tblNguoiDungs.Any(x => x.Email == model.Email);
                if (checkEmail)
                {
                    ModelState.AddModelError("Email", "Email này đã tồn tại!");
                    return PartialView("_CreateUserModal", model);
                }

                // 2. Gán mặc định
                if (string.IsNullOrEmpty(model.VaiTro)) model.VaiTro = "KhachHang";

                // 3. Lưu
                db.tblNguoiDungs.Add(model);
                db.SaveChanges();

                // 4. QUAN TRỌNG: Trả về JSON success = true để Javascript biết mà reload trang
                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }

            // Nếu lỗi Validation, trả về Partial View để hiện lỗi đỏ
            return PartialView("_CreateUserModal", model);
        }

        // 3. Action Xem chi tiết (GET)
        [HttpGet]
        public ActionResult Details(int id)
        {
            // Tìm người dùng theo ID
            var user = db.tblNguoiDungs.Find(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            // Trả về PartialView để hiển thị lên Popup
            return PartialView("_UserDetailsModal", user);
        }

        // 4. Action Sửa - Mở Popup (GET)
        [HttpGet]
        public ActionResult EditUser(int id)
        {
            var user = db.tblNguoiDungs.Find(id);
            if (user == null) return HttpNotFound();
            return PartialView("_EditUserModal", user);
        }

        // 5. Action Sửa - Lưu dữ liệu (POST)
        [HttpPost]
        public ActionResult EditUser(tblNguoiDung model)
        {
            // Bỏ qua validate mật khẩu vì khi sửa có thể không cần nhập lại pass
            if (ModelState.IsValid || (string.IsNullOrEmpty(model.MatKhau) && ModelState.IsValidField("Email")))
            {
                var userInDb = db.tblNguoiDungs.Find(model.IDND);
                if (userInDb != null)
                {
                    // Cập nhật từng trường (Tránh lỗi mất dữ liệu cũ)
                    userInDb.HoTen = model.HoTen;
                    userInDb.Email = model.Email;
                    userInDb.SDT = model.SDT;
                    userInDb.NgaySinh = model.NgaySinh;
                    userInDb.GioiTinh = model.GioiTinh;
                    userInDb.DiaChi = model.DiaChi;
                    userInDb.VaiTro = model.VaiTro;

                    // Logic xử lý mật khẩu: Chỉ cập nhật nếu người dùng nhập mới
                    if (!string.IsNullOrEmpty(model.MatKhau))
                    {
                        userInDb.MatKhau = model.MatKhau;
                    }

                    db.SaveChanges();
                    return Json(new { success = true }, JsonRequestBehavior.AllowGet);
                }
            }
            // Nếu lỗi thì trả về form để hiện thông báo
            return PartialView("_EditUserModal", model);
        }

        // 6. Action Xóa - Mở Popup xác nhận (GET)
        [HttpGet]
        public ActionResult DeleteUser(int id)
        {
            var user = db.tblNguoiDungs.Find(id);
            if (user == null) return HttpNotFound();
            return PartialView("_DeleteUserModal", user);
        }

        // 7. Action Xóa - Thực hiện xóa (POST)
        [HttpPost]
        public ActionResult DeleteUserConfirm(int id)
        {
            try
            {
                var user = db.tblNguoiDungs.Find(id);
                if (user != null)
                {
                    db.tblNguoiDungs.Remove(user);
                    db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Không tìm thấy người dùng này." });
            }
            catch (Exception ex)
            {
                // Lỗi thường gặp: User này đã có đơn hàng/bình luận (ràng buộc khóa ngoại)
                return Json(new { success = false, message = "Không thể xóa user này vì họ đã có dữ liệu liên quan (đơn hàng, bình luận...)." });
            }
        }
        //================== Kết thúc QUẢN LÝ NGƯỜI DÙNG ==================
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
        //================== QUẢN LÝ SẢN PHẨM ==================
        
        [HttpGet]
        public ActionResult TrangSanPham()
        {
            // Kiểm tra đăng nhập
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Lấy danh sách sản phẩm, sắp xếp giảm dần theo ID
            // .Include("tblThuongHieu") để lấy được tên hãng (Dell, Apple...) thay vì chỉ lấy mã số
            var products = db.tblSanPhams.Include("tblThuongHieu").OrderByDescending(x => x.IDSP).ToList();

            return View(products);
        }
        // ================== THÊM MỚI SẢN PHẨM (MODAL) ==================

        // Action hiển thị Form thêm mới (GET)
        [HttpGet]
        public ActionResult CreateProductModal()
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Dropdown Thương hiệu
            ViewBag.MaTH = new SelectList(db.tblThuongHieux, "MaTH", "TenTH");

            // Dropdown Danh mục (cho phép chọn nhiều)
            ViewBag.ListDanhMuc = db.tblDanhMucs.ToList();

            return PartialView("_CreateProductModal", new tblSanPham());
        }

        // Thêm vào class AdminController

        // ================== UPLOAD HÌNH ẢNH ==================

        // [POST] /Admin/UploadImage
        [HttpPost]
        public ActionResult UploadImage(HttpPostedFileBase file, string type) // <-- Thêm tham số 'type'
        {
            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    // 1. Kiểm tra định dạng file
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var fileExtension = Path.GetExtension(file.FileName).ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return Json(new { success = false, message = "Chỉ chấp nhận file ảnh (jpg, png, gif, webp)" });
                    }

                    // 2. Kiểm tra kích thước (Max 5MB)
                    if (file.ContentLength > 5 * 1024 * 1024)
                    {
                        return Json(new { success = false, message = "Kích thước file không được vượt quá 5MB" });
                    }

                    // 3. XỬ LÝ ĐƯỜNG DẪN DỰA VÀO LOẠI ẢNH (QUAN TRỌNG)
                    string folderName = "";

                    // Nếu type gửi lên là "related" thì lưu vào AnhLienQuan, ngược lại là AnhDaiDien
                    if (type == "related")
                    {
                        folderName = "~/Content/AnhLienQuan/";
                    }
                    else
                    {
                        folderName = "~/Content/AnhDaiDien/";
                    }

                    // Tạo đường dẫn vật lý
                    var uploadPath = Server.MapPath(folderName);

                    // Tạo thư mục nếu chưa tồn tại
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    // 4. Tạo tên file ngẫu nhiên
                    var fileName = Guid.NewGuid().ToString() + fileExtension;
                    var filePath = Path.Combine(uploadPath, fileName);

                    // 5. Lưu file
                    file.SaveAs(filePath);

                    // 6. Trả về kết quả
                    return Json(new
                    {
                        success = true,
                        fileName = fileName,
                        // Trả về đường dẫn đúng để hiển thị preview ngay lập tức
                        fileUrl = folderName.Replace("~", "") + fileName
                    });
                }

                return Json(new { success = false, message = "Không có file được chọn" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi upload: " + ex.Message });
            }
        }
        // ================== TẠO SẢN PHẨM MỚI (CẬP NHẬT) ==================

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult CreateProduct(tblSanPham model, int[] DanhMucIds, string[] HinhAnhUrls)
        {
            try
            {
                // 1. Kiểm tra và gán ảnh đại diện
                if (string.IsNullOrEmpty(model.AnhDaiDienSP))
                {
                    model.AnhDaiDienSP = "no-image.png";
                }

                // 2. Gán giá trị mặc định
                if (model.SoLuongTonKho == 0) model.SoLuongTonKho = 1;
                if (model.GiamGia == 0) model.GiamGia = 0;

                // 3. Lưu sản phẩm
                db.tblSanPhams.Add(model);
                db.SaveChanges();

                // 4. Lưu danh mục sản phẩm
                if (DanhMucIds != null && DanhMucIds.Length > 0)
                {
                    foreach (var dmId in DanhMucIds)
                    {
                        var spDm = new tblSanPham_DanhMuc
                        {
                            IDSP = model.IDSP,
                            MaDM = dmId
                        };
                        db.tblSanPham_DanhMuc.Add(spDm);
                    }
                    db.SaveChanges();
                }

                // 5. Lưu danh sách hình ảnh
                if (HinhAnhUrls != null && HinhAnhUrls.Length > 0)
                {
                    foreach (var fileName in HinhAnhUrls)
                    {
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            var hinhAnh = new tblHinAnh
                            {
                                IDSP = model.IDSP,
                                HinhAnh = fileName // Chỉ lưu tên file, không lưu đường dẫn đầy đủ
                            };
                            db.tblHinAnhs.Add(hinhAnh);
                        }
                    }
                    db.SaveChanges();
                }

                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ================== XEM CHI TIẾT SẢN PHẨM ==================
        [HttpGet]
        public ActionResult ProductDetailsModal(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Tìm sản phẩm theo ID
            var product = db.tblSanPhams.Find(id);

            if (product == null)
            {
                return HttpNotFound();
            }

            // Load thêm danh sách ảnh phụ (nếu Lazy Loading chưa bật thì cần Query)
            // Lưu ý: Entity Framework thường tự động load bảng liên quan (tblHinAnhs, tblThuongHieu) 
            // nếu bạn đã cấu hình đúng trong .edmx. Nếu chưa, ta có thể view trực tiếp từ Model.

            return PartialView("_ProductDetailsModal", product);
        }

        // ================== CHỈNH SỬA SẢN PHẨM ==================

        // 1. Action hiển thị Form chỉnh sửa (GET)
        [HttpGet]
        public ActionResult EditProductModal(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Tìm sản phẩm theo ID
            var product = db.tblSanPhams.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            // Chuẩn bị dữ liệu cho Dropdown
            ViewBag.MaTH = new SelectList(db.tblThuongHieux, "MaTH", "TenTH", product.MaTH);
            ViewBag.ListDanhMuc = db.tblDanhMucs.ToList();

            // Lấy danh mục đã chọn của sản phẩm
            var selectedDanhMuc = db.tblSanPham_DanhMuc
                .Where(x => x.IDSP == id)
                .Select(x => x.MaDM)
                .ToList();
            ViewBag.SelectedDanhMuc = selectedDanhMuc;

            // Lấy danh sách hình ảnh của sản phẩm
            var hinhAnhs = db.tblHinAnhs
                .Where(x => x.IDSP == id)
                .Select(x => x.HinhAnh)
                .ToList();
            ViewBag.HinhAnhs = hinhAnhs;

            return PartialView("_EditProductModal", product);
        }

        // 2. Action Xử lý cập nhật sản phẩm (POST)
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult EditProduct(tblSanPham model, int[] DanhMucIds, string[] HinhAnhUrls, string[] ExistingImages)
        {
            try
            {
                // Tìm sản phẩm trong database
                var product = db.tblSanPhams.Find(model.IDSP);
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                // Cập nhật thông tin sản phẩm
                product.TenSP = model.TenSP;
                product.MaTH = model.MaTH;
                product.Gia = model.Gia;
                product.GiamGia = model.GiamGia;
                product.SoLuongTonKho = model.SoLuongTonKho;
                product.AnhDaiDienSP = model.AnhDaiDienSP;
                product.DacDiemNoiBat = model.DacDiemNoiBat;
                product.CardDoHoa = model.CardDoHoa;
                product.LoaiRAM = model.LoaiRAM;
                product.DungLuongRAM = model.DungLuongRAM;
                product.SoKheRAM = model.SoKheRAM;
                product.OCung = model.OCung;
                product.CongNgheManHinh = model.CongNgheManHinh;
                product.KichThuocManHinh = model.KichThuocManHinh;
                product.DoPhanGiaiManHinh = model.DoPhanGiaiManHinh;
                product.Pin = model.Pin;
                product.HeDieuHanh = model.HeDieuHanh;
                product.LoaiCPU = model.LoaiCPU;
                product.CongGiaoTiep = model.CongGiaoTiep;

                // Lưu thay đổi sản phẩm
                db.SaveChanges();

                // ===== XỬ LÝ DANH MỤC =====
                // Xóa tất cả danh mục cũ
                var oldDanhMuc = db.tblSanPham_DanhMuc.Where(x => x.IDSP == model.IDSP).ToList();
                db.tblSanPham_DanhMuc.RemoveRange(oldDanhMuc);
                db.SaveChanges();

                // Thêm danh mục mới
                if (DanhMucIds != null && DanhMucIds.Length > 0)
                {
                    foreach (var dmId in DanhMucIds)
                    {
                        var spDm = new tblSanPham_DanhMuc
                        {
                            IDSP = model.IDSP,
                            MaDM = dmId
                        };
                        db.tblSanPham_DanhMuc.Add(spDm);
                    }
                    db.SaveChanges();
                }

                // ===== XỬ LÝ HÌNH ẢNH =====
                // Xóa tất cả hình ảnh cũ (trừ những ảnh được giữ lại)
                var oldImages = db.tblHinAnhs.Where(x => x.IDSP == model.IDSP).ToList();

                // Nếu có danh sách ảnh cũ được giữ lại
                if (ExistingImages != null && ExistingImages.Length > 0)
                {
                    // Chỉ xóa những ảnh không nằm trong danh sách giữ lại
                    var imagesToDelete = oldImages.Where(x => !ExistingImages.Contains(x.HinhAnh)).ToList();
                    db.tblHinAnhs.RemoveRange(imagesToDelete);
                }
                else
                {
                    // Xóa tất cả ảnh cũ nếu không có ảnh nào được giữ lại
                    db.tblHinAnhs.RemoveRange(oldImages);
                }
                db.SaveChanges();

                // Thêm hình ảnh mới (nếu có)
                if (HinhAnhUrls != null && HinhAnhUrls.Length > 0)
                {
                    foreach (var fileName in HinhAnhUrls)
                    {
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            var hinhAnh = new tblHinAnh
                            {
                                IDSP = model.IDSP,
                                HinhAnh = fileName
                            };
                            db.tblHinAnhs.Add(hinhAnh);
                        }
                    }
                    db.SaveChanges();
                }

                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ================== XÓA SẢN PHẨM ==================

        // 1. Action hiển thị Popup xác nhận xóa (GET)
        [HttpGet]
        public ActionResult DeleteProductModal(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var product = db.tblSanPhams.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            return PartialView("_DeleteProductModal", product);
        }

        // 2. Action thực hiện xóa (POST)
        [HttpPost]
        public ActionResult DeleteProduct(int id)
        {
            try
            {
                var product = db.tblSanPhams.Find(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                // Xóa danh mục sản phẩm
                var danhMucs = db.tblSanPham_DanhMuc.Where(x => x.IDSP == id).ToList();
                db.tblSanPham_DanhMuc.RemoveRange(danhMucs);

                // Xóa hình ảnh
                var hinhAnhs = db.tblHinAnhs.Where(x => x.IDSP == id).ToList();
                db.tblHinAnhs.RemoveRange(hinhAnhs);

                // Xóa đánh giá (nếu có)
                var danhGias = db.tblDanhGias.Where(x => x.IDSP == id).ToList();
                db.tblDanhGias.RemoveRange(danhGias);

                // Xóa sản phẩm
                db.tblSanPhams.Remove(product);
                db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Không thể xóa sản phẩm này vì có dữ liệu liên quan (đơn hàng đang xử lý, hóa đơn...)" });
            }
        }
        //================== Kết thúc QUẢN LÝ SẢN PHẨM ==================


    }
}