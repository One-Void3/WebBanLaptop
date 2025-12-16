using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Ban_Laptop.Models;

namespace Web_Ban_Laptop.Controllers
{
    // GioHangController xử lý các chức năng giỏ hàng
    public class GioHangController : Controller
    {
        QL_LapTopEntities1 db = new QL_LapTopEntities1();

        // GET: GioHang
        public ActionResult Index()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null) cart = new List<CartItem>();

            ViewBag.Total = cart.Sum(x => x.Gia * x.SoLuong);
            return View(cart);
        }

        // Add product to cart (Đã sửa lỗi tính giá và thêm check tồn kho)
        public ActionResult AddToCart(int id, int qty = 1)
        {
            var product = db.tblSanPhams.Find(id);
            if (product == null) return HttpNotFound();

            // 1. KIỂM TRA TỒN KHO
            if (product.SoLuongTonKho < qty)
            {
                // Cách đơn giản nhất: Return thông báo lỗi hoặc script alert
                return Content("<script>alert('Sản phẩm này chỉ còn " + product.SoLuongTonKho + " chiếc trong kho!'); window.history.back();</script>");
            }

            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
            }

            var item = cart.FirstOrDefault(x => x.IDSP == id);
            if (item == null)
            {
                // 2. SỬA LỖI TÍNH GIÁ
                // Nếu có giảm giá thì lấy Giá gốc - Giảm giá. Nếu không thì lấy Giá gốc.
                decimal giaBan = product.Gia;
                if (product.GiamGia > 0)
                {
                    giaBan = product.Gia - (product.GiamGia ?? 0);
                }

                cart.Add(new CartItem
                {
                    IDSP = product.IDSP,
                    TenSP = product.TenSP,
                    AnhDaiDienSP = product.AnhDaiDienSP,
                    Gia = giaBan, // Đã dùng giá đúng
                    SoLuong = qty
                });
            }
            else
            {
                // Kiểm tra lại tồn kho khi cộng dồn số lượng
                if (product.SoLuongTonKho < (item.SoLuong + qty))
                {
                    return Content("<script>alert('Bạn đã có " + item.SoLuong + " sản phẩm trong giỏ. Kho chỉ còn " + product.SoLuongTonKho + " chiếc.'); window.history.back();</script>");
                }
                item.SoLuong += qty;
            }

            Session["Cart"] = cart;
            if (Session["User"] != null)
            {
                UpdateCartToDatabase();
            }
            return RedirectToAction("Index");
        }


        // 3. THÊM ACTION MUA NGAY (Cho nút "Mua ngay" ở trang Detail)
        public ActionResult BuyNow(int id)
        {
            // Gọi lại hàm AddToCart để tái sử dụng logic thêm và check kho
            // Lưu ý: AddToCart đang trả về Redirect, nên ta cần chỉnh sửa nhẹ hoặc copy logic.
            // Để đơn giản, ta gọi AddToCart nhưng return về ThanhToan
            
            // Tự gọi logic thêm vào giỏ ở đây cho nhanh gọn:
            var product = db.tblSanPhams.Find(id);
            if (product == null) return HttpNotFound();
            
            // Check kho
            if(product.SoLuongTonKho < 1) 
                 return Content("<script>alert('Sản phẩm đã hết hàng!'); window.history.back();</script>");

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var item = cart.FirstOrDefault(x => x.IDSP == id);
            
            if (item == null)
            {
                 decimal giaBan = product.Gia - (product.GiamGia ?? 0);
                 cart.Add(new CartItem {
                     IDSP = product.IDSP,
                     TenSP = product.TenSP,
                     AnhDaiDienSP = product.AnhDaiDienSP,
                     Gia = giaBan,
                     SoLuong = 1
                 });
            }
            // Nếu đã có thì không cộng thêm hoặc cộng thêm tùy logic, ở đây giữ nguyên 1 để đi thanh toán
            
            Session["Cart"] = cart;
            
            // Chuyển hướng ngay sang trang Thanh Toán
            return RedirectToAction("Index", "ThanhToan");
        }

        public ActionResult Remove(int id)
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(x => x.IDSP == id);
                if (item != null)
                {
                    cart.Remove(item);
                    Session["Cart"] = cart;
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult UpdateQuantity(int id, int qty)
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(x => x.IDSP == id);
                if (item != null)
                {
                    // Check tồn kho khi update
                    var product = db.tblSanPhams.Find(id);
                    if (product != null && product.SoLuongTonKho < qty)
                    {
                         // Nếu nhập quá số lượng, tự động set về max tồn kho
                         item.SoLuong = product.SoLuongTonKho ?? 0;
                    }
                    else
                    {
                        item.SoLuong = qty;
                    }
                    Session["Cart"] = cart;
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult Clear()
        {
            Session["Cart"] = null;
            return RedirectToAction("Index");
        }

        // Hàm này dùng cho AJAX: Thêm vào giỏ và trả về số lượng mới[Chí Tâm]
        [HttpPost]
        public ActionResult AddToCartJson(int id)
        {
            var product = db.tblSanPhams.Find(id);
            if (product == null) return Json(new { success = false, msg = "Sản phẩm không tồn tại" });

            // Lấy giỏ hàng
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null) cart = new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.IDSP == id);
            if (item == null)
            {
                // Logic tính giá
                decimal giaBan = product.Gia;
                if (product.GiamGia > 0) giaBan = product.Gia - (product.GiamGia ?? 0);

                cart.Add(new CartItem
                {
                    IDSP = product.IDSP,
                    TenSP = product.TenSP,
                    AnhDaiDienSP = product.AnhDaiDienSP,
                    Gia = giaBan,
                    SoLuong = 1
                });
            }
            else
            {
                item.SoLuong++;
            }

            Session["Cart"] = cart;

            // Tính tổng số lượng để cập nhật lên Icon
            int totalQty = cart.Sum(x => x.SoLuong);

            // Trả về JSON để JavaScript xử lý
            return Json(new { success = true, count = totalQty });
        }


        // Trong GioHangController
        public void UpdateCartToDatabase()
        {
            if (Session["User"] != null)
            {
                var userSession = Session["User"] as tblNguoiDung;
                var cart = Session["Cart"] as List<CartItem>;

                // 1. Chuyển List giỏ hàng thành chuỗi JSON
                string jsonCart = JsonConvert.SerializeObject(cart);

                // 2. Lưu vào DB
                var userInDb = db.tblNguoiDungs.Find(userSession.IDND);
                userInDb.DataGioHang = jsonCart;
                db.SaveChanges();
            }
        }
    }
}