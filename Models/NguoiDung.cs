using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("tblNguoiDung")] // Map đúng tên bảng trong SQL
public class NguoiDung
{
    [Key]
    public int IDND { get; set; }

    [Required(ErrorMessage = "Họ tên không được để trống")]
    public string HoTen { get; set; }

    public string GioiTinh { get; set; } // Nam/Nữ

    public string SDT { get; set; }

    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress]
    public string Email { get; set; }

    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    public string MatKhau { get; set; }

    public DateTime? NgaySinh { get; set; }

    public string DiaChi { get; set; }

    public string VaiTro { get; set; } // KhachHang hoặc Admin
}