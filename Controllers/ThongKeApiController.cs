using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Web_Ban_Laptop.Controllers
{
    public class ThongKeApiController : ApiController
    {
        QL_LapTopEntities1 db = new QL_LapTopEntities1();

        // 1. API Lấy dữ liệu biểu đồ cột (7 ngày qua)
        [HttpGet]
        public IHttpActionResult GetBieuDoDonHang()
        {
            try
            {
                var sevenDaysAgoForChart = DateTime.Now.AddDays(-6).Date;

                // Lấy dữ liệu từ DB
                var dataDB = db.tblDonHangs
                    .Where(d => d.NgayDH >= sevenDaysAgoForChart)
                    .GroupBy(d => System.Data.Entity.DbFunctions.TruncateTime(d.NgayDH))
                    .Select(g => new { Ngay = g.Key.Value, SoDon = g.Count() })
                    .ToList();

                // Chuẩn hóa dữ liệu (Điền số 0 vào những ngày không có đơn)
                List<object> result = new List<object>();
                for (int i = 6; i >= 0; i--)
                {
                    var date = DateTime.Now.AddDays(-i).Date;
                    var item = dataDB.FirstOrDefault(x => x.Ngay == date);
                    result.Add(new
                    {
                        Ngay = date.ToString("dd/MM"),
                        SoDon = item != null ? item.SoDon : 0
                    });
                }

                return Ok(result);
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // 2. API Lấy dữ liệu biểu đồ tròn (Trạng thái đơn hàng)
        [HttpGet]
        public IHttpActionResult GetPhanLoaiDonHang()
        {
            try
            {
                // Đếm số lượng theo từng trạng thái
                var data = new
                {
                    ChoXuLy = db.tblDonHangs.Count(d => d.TrangThaiDH == "Đang chờ xử lý"),
                    DangGiao = db.tblDonHangs.Count(d => d.TrangThaiDH == "Đang giao hàng"),
                    HoanThanh = db.tblDonHangs.Count(d => d.TrangThaiDH == "Hoàn thành"),
                    DaHuy = db.tblDonHangs.Count(d => d.TrangThaiDH == "Đã hủy")
                };
                return Ok(data);
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // 3. API Lấy danh sách đơn hàng mới (Top 10)
        [HttpGet]
        public IHttpActionResult GetDonHangMoi()
        {
            try
            {
                var data = db.tblDonHangs
                    .OrderByDescending(d => d.NgayDH)
                    .Take(10)
                    .Select(d => new
                    {
                        d.MaDH,
                        NgayDH = d.NgayDH, // JSON sẽ tự format ngày
                        d.TenNguoiNhan,
                        TongTien = d.TongTien
                    })
                    .ToList();
                return Ok(data);
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // 4. API Lấy liên hệ mới (Top 5)
        [HttpGet]
        public IHttpActionResult GetLienHeMoi()
        {
            try
            {
                var data = db.tblLienHes
                    .OrderByDescending(l => l.NgayLH)
                    .Take(5)
                    .Select(l => new
                    {
                        l.EmailNgLH,
                        l.SDTNgLH,
                        NgayLH = l.NgayLH
                    })
                    .ToList();
                return Ok(data);
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }
    }
}