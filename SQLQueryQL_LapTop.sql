create database QL_LapTop
go
use QL_LapTop

create table tblNguoiDung
(
	IDND int identity(1,1) not null,
	HoTen nvarchar(100) not null,
	GioiTinh nvarchar(10),
	SDT varchar(20),
	MaSinhVien varchar(20),
	Email varchar(255) not null,
	EmailSinhVien NVARCHAR(250) NULL,
	AnhTheSinhVien NVARCHAR(MAX) NULL,
	TrangThaiSV INT DEFAULT 0,--Cột trạng thái: 0=Chưa xác thực, 1=Chờ duyệt (ảnh), 2=Đã xác thực (sinh viên), 3=Bị từ chối
	MatKhau varchar(255) not null,
	NgaySinh date,
	DiaChi nvarchar(255),
	VaiTro nvarchar(50) default N'KhachHang', -- (KhachHang,Admin)
	ResetPasswordToken VARCHAR(100) NULL,-- token
	ResetPasswordExpiry DATETIME NULL,
	DataGioHang NVARCHAR(MAX) NULL,
	CONSTRAINT UQ_Email UNIQUE (Email),
	constraint CK_TrangThaiSV check(TrangThaiSV in (0,1,2,3)),
	constraint PK_tblNguoiDung primary key(IDND),
	CONSTRAINT CK_VaiTro CHECK (VaiTro IN (N'KhachHang', N'Admin'))
)
go

create table tblDanhMuc
(
	MaDM int identity(1,1) not null,
	TenDM nvarchar(100),
	MoTa nvarchar(1000),
	constraint PK_tblDanhMuc primary key(MaDM)
)
go

CREATE TABLE tblThuongHieu (
    MaTH INT IDENTITY(1,1) NOT NULL,
    TenTH NVARCHAR(100) NOT NULL, -- Tên thương hiệu
	QuocGia nvarchar(100),
    MoTa NVARCHAR(1000),          -- Mô tả thêm nếu cần
    CONSTRAINT PK_tblThuongHieu PRIMARY KEY (MaTH)
)
go

create table tblSanPham
(
	IDSP int identity(1,1) not null,
	MaTH int,
	TenSP nvarchar(255) not null,
	AnhDaiDienSP nvarchar(255),
	Gia decimal(18,2) not null,
	GiamGia decimal(18,2) default 0,
	DacDiemNoiBat nvarchar(1000),
	CardDoHoa nvarchar(500),
	LoaiRAM nvarchar(500),
	DungLuongRAM nvarchar(50),
	SoKheRAM nvarchar(500),
	OCung nvarchar(500),
	CongNgheManHinh NVARCHAR(500),
	KichThuocManHinh nvarchar(20),
	DoPhanGiaiManHinh nvarchar(50),
	Pin nvarchar(500),
	HeDieuHanh nvarchar(500),
	LoaiCPU nvarchar(500),
	CongGiaoTiep nvarchar(500),
	SoLuongTonKho int default 0,
	constraint CK_Gia check(Gia>=0),
	constraint GiamGia check(GiamGia<Gia and GiamGia >=0),
	constraint CK_SoLuongTonKho check(SoLuongTonKho >=0),
	constraint PK_tblSanPham primary key(IDSP),
	CONSTRAINT FK_tblSanPham_tblThuongHieu FOREIGN KEY (MaTH) REFERENCES tblThuongHieu(MaTH)

)
go

CREATE TABLE tblSanPham_DanhMuc (
  IDSPDM int identity(1,1) not null,
  IDSP INT NOT NULL,
  MaDM INT NOT NULL,
  CONSTRAINT PK_tblSanPham_DanhMuc PRIMARY KEY (IDSPDM),
  CONSTRAINT FK_SPD_SanPham FOREIGN KEY (IDSP) REFERENCES tblSanPham(IDSP),
  CONSTRAINT FK_SPD_DanhMuc FOREIGN KEY (MaDM) REFERENCES tblDanhMuc(MaDM)
);


create table tblHinAnh
(
	MaHA int identity not null,
	IDSP int,
	HinhAnh nvarchar(255),
	constraint PK_tblHinAnh primary key(MaHA),
	constraint FK_tblHinAnh_tblSanPham foreign key(IDSP) references tblSanPham(IDSP)
)
go

create table tblDonHang 
(
	MaDH int identity(1,1) not null,
	IDND int,
	TenNguoiNhan nvarchar(100),
	SDTNguoiNhan varchar(20),
	EmailNguoiNhan nvarchar(100),
	NgayDH date default getdate() not null,-- ngày lập hóa đơn
	DiaChiGiaoHang nvarchar(255) not null,
	TongTien decimal(18,2),
	GhiChu nvarchar(500),
	TrangThaiDH nvarchar(50) default N'Đang chờ xử lý',
	PhiVanChuyen decimal(18,2) default 0,
	constraint CK_TrangThaiDH check(TrangThaiDH in(N'Đang chờ xử lý',N'Đang giao hàng',N'Đã hủy',N'Hoàn thành')),
	constraint CK_PhiVanChuyen check(PhiVanChuyen >=0),
	constraint PK_tblDonHang primary key(MaDH),
	constraint FK_tblDonHang_tblNguoiDung foreign key(IDND) references tblNguoiDung(IDND)
)
go



create table tblChiTietDH
(
	MaCTDH int identity(1,1) not null,
	MaDH int,
	IDSP int,
	GiaBan decimal(18,2) not null,
	SoLuong int not null,
	constraint CK_GiaBan check(GiaBan >=0),
	constraint CK_SoLuong check(SoLuong >=0),
	constraint PK_tblChiTietDH primary key(MaCTDH),
	constraint FK_tblChiTietDH_tblSanPham foreign key(IDSP) references tblSanPham(IDSP),
	constraint FK_tblChiTietDH_tblDonHang foreign key(MaDH) references tblDonHang(MaDH)
)
go

create table tblThanhToan
(
	MaTT int identity(1,1) not null,
	MaDH int,
	PhuongThucTT nvarchar(50) default N'Tiền mặt', -- (Tiền mặt, Thẻ ngân hàng)
	NgayTT date default getdate(),
	ThanhTien decimal(18,2),
	TrangThaiTT nvarchar(50) default N'Chưa thanh toán',--(Chưa thanh toán, đã thanh toán)
	constraint CK_TrangThaiTT CHECK (TrangThaiTT IN (N'Chưa thanh toán', N'Đã thanh toán')),
	constraint CK_PhuongThucTT CHECK (PhuongThucTT IN (N'Tiền mặt', N'Thẻ ngân hàng')),
	constraint PK_tblThanhToan primary key(MaTT),
	constraint FK_tblThanhToan_tblDonHang foreign key(MaDH) references tblDonHang(MaDH)
)
go

create table tblDanhGia 
(
	MaDG int identity(1,1) not null,
	IDSP int,
	IDND int,
	TenNguoiDG nvarchar(100),
	SoSao int,-- từ 1 đến 5 
	BinhLuan nvarchar(500),
	NgayDanhGia datetime default getdate(),
	constraint CK_SoSao CHECK (SoSao BETWEEN 1 AND 5),
	constraint PK_tblDanhGia primary key(MaDG),
	constraint FK_tblDanhGia_tblNguoiDung foreign key(IDND) references tblNguoiDung(IDND),
	constraint FK_tblDanhGia_tblSanPham foreign key(IDSP) references tblSanPham(IDSP)
)
go

create table tblLienHe
(
	MaLH int identity(1,1) not null,
	IDND int null,
	NgayLH datetime default getdate(),
	GioTinhNgLH nvarchar(10),
	EmailNgLH nvarchar(255),
	SDTNgLH varchar(20),
	VanBanLH nvarchar(500),
	constraint PK_tblLienHe primary key(MaLH),
	constraint FK_tblLienHe_tblNguoiDung foreign key(IDND) references tblNguoiDung(IDND)
)
go

CREATE UNIQUE INDEX UQ_EmailSV_Filtered 
ON tblNguoiDung(EmailSinhVien) 
WHERE EmailSinhVien IS NOT NULL;
go





--ALTER DATABASE QL_LapTop SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
--DROP DATABASE QL_LapTop;



