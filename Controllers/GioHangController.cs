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

        public void UpdateCartToDatabase()
        {
            if (Session["User"] != null)
            {
                var userSession = Session["User"] as tblNguoiDung;
                var cart = Session["Cart"] as List<CartItem>;

                // Nếu giỏ hàng null hoặc rỗng thì lưu chuỗi rỗng hoặc "[]"
                if (cart == null) cart = new List<CartItem>();

                string jsonCart = JsonConvert.SerializeObject(cart);

                var userInDb = db.tblNguoiDungs.Find(userSession.IDND);
                if (userInDb != null)
                {
                    userInDb.DataGioHang = jsonCart;
                    db.SaveChanges(); // LƯU VÀO SQL
                }
            }
        }

        // GET: GioHang
        public ActionResult Index()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null) cart = new List<CartItem>();

            // 1. Tính tổng tiền gốc
            decimal tongTienGoc = cart.Sum(x => x.Gia * x.SoLuong);
            decimal giamGia = 0;

            // 2. Kiểm tra sinh viên
            if (Session["User"] != null)
            {
                var user = Session["User"] as tblNguoiDung;
                var userInDb = db.tblNguoiDungs.Find(user.IDND);

                if (userInDb != null && userInDb.TrangThaiSV == 2)
                {
                    giamGia = tongTienGoc * 0.05m;
                }
            }

            ViewBag.TongTienGoc = tongTienGoc;
            ViewBag.GiamGia = giamGia;
            ViewBag.Total = tongTienGoc - giamGia;

            return View(cart);
        }

        // Add product to cart (Đã sửa lỗi tính giá và thêm check tồn kho)
        public ActionResult AddToCart(int id, int qty = 1)
        {
            var product = db.tblSanPhams.Find(id);
            if (product == null) return HttpNotFound();

            if (product.SoLuongTonKho < qty)
            {
                return Content("<script>alert('Sản phẩm này chỉ còn " + product.SoLuongTonKho + " chiếc trong kho!'); window.history.back();</script>");
            }

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var item = cart.FirstOrDefault(x => x.IDSP == id);

            if (item == null)
            {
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
                    Gia = giaBan,
                    SoLuong = qty
                });
            }
            else
            {
                if (product.SoLuongTonKho < (item.SoLuong + qty))
                {
                    return Content("<script>alert('Kho chỉ còn " + product.SoLuongTonKho + " chiếc.'); window.history.back();</script>");
                }
                item.SoLuong += qty;
            }

            Session["Cart"] = cart;

            // --- GỌI HÀM LƯU ---
            UpdateCartToDatabase();

            return RedirectToAction("Index");
        }


        // 3. THÊM ACTION MUA NGAY (Cho nút "Mua ngay" ở trang Detail)
        public ActionResult BuyNow(int id)
        {
            var product = db.tblSanPhams.Find(id);
            if (product == null) return HttpNotFound();

            if (product.SoLuongTonKho < 1)
                return Content("<script>alert('Sản phẩm đã hết hàng!'); window.history.back();</script>");

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var item = cart.FirstOrDefault(x => x.IDSP == id);

            if (item == null)
            {
                decimal giaBan = product.Gia - (product.GiamGia ?? 0);
                cart.Add(new CartItem
                {
                    IDSP = product.IDSP,
                    TenSP = product.TenSP,
                    AnhDaiDienSP = product.AnhDaiDienSP,
                    Gia = giaBan,
                    SoLuong = 1
                });
            }

            Session["Cart"] = cart;

            // --- GỌI HÀM LƯU ---
            UpdateCartToDatabase();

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

                    // --- GỌI HÀM LƯU ---
                    UpdateCartToDatabase();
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
                    var product = db.tblSanPhams.Find(id);
                    if (product != null && product.SoLuongTonKho < qty)
                    {
                        item.SoLuong = product.SoLuongTonKho ?? 0;
                    }
                    else
                    {
                        item.SoLuong = qty;
                    }
                    Session["Cart"] = cart;

                    // --- GỌI HÀM LƯU ---
                    UpdateCartToDatabase();
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult Clear()
        {
            Session["Cart"] = null;

            // --- GỌI HÀM LƯU (Để xóa trong DB luôn) ---
            UpdateCartToDatabase();

            return RedirectToAction("Index");
        }

        // Hàm này dùng cho AJAX: Thêm vào giỏ và trả về số lượng mới[Chí Tâm]
        [HttpPost]
        public ActionResult AddToCartJson(int id)
        {
            var product = db.tblSanPhams.Find(id);
            if (product == null) return Json(new { success = false, msg = "Sản phẩm không tồn tại" });

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var item = cart.FirstOrDefault(x => x.IDSP == id);

            if (item == null)
            {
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

            // --- GỌI HÀM LƯU ---
            UpdateCartToDatabase();

            int totalQty = cart.Sum(x => x.SoLuong);
            return Json(new { success = true, count = totalQty });
        }



        
    }
}