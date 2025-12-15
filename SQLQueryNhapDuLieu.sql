
--use QL_LapTop
--go

INSERT INTO dbo.tblNguoiDung (HoTen, GioiTinh, SDT, Email, MatKhau, NgaySinh, DiaChi, VaiTro)
VALUES 
(N'Nguyễn Văn A', N'Nam', '0901234567', 'laptopstore037@gmail.com', 'laptopstore123', '1990-01-01', N'Hà Nội', N'Admin'),
(N'Trần Thị B', N'Nữ', '0912345678', 'user1@gmail.com', 'user123', '1995-02-15', N'Hồ Chí Minh', N'KhachHang'),
(N'Lê Văn C', N'Nam', '0923456789', 'user2@gmail.com', 'user123', '1992-03-20', N'Đà Nẵng', N'KhachHang'),
(N'Phạm Thị D', N'Nữ', '0934567890', 'user3@gmail.com', 'user123', '1998-04-10', N'Cần Thơ', N'KhachHang'),
(N'Hoàng Văn E', N'Nam', '0945678901', 'user4@gmail.com', 'user123', '1993-05-25', N'Hải Phòng', N'KhachHang'),
(N'Đỗ Thị F', N'Nữ', '0956789012', 'user5@gmail.com', 'user123', '1996-06-30', N'Bình Dương', N'KhachHang'),
(N'Ngô Văn G', N'Nam', '0967890123', 'user6@gmail.com', 'user123', '1991-07-12', N'Quảng Ninh', N'KhachHang'),
(N'Vũ Thị H', N'Nữ', '0978901234', 'user7@gmail.com', 'user123', '1994-08-18', N'Bắc Ninh', N'KhachHang'),
(N'Bùi Văn I', N'Nam', '0989012345', 'user8@gmail.com', 'user123', '1997-09-05', N'Nam Định', N'KhachHang'),
(N'Tạ Thị K', N'Nữ', '0990123456', 'user9@gmail.com', 'user123', '1999-10-22', N'Nghệ An', N'KhachHang');
go



INSERT INTO tblDanhMuc (TenDM, MoTa)
VALUES 
(N'Gaming', N'Dành cho các dòng laptop chuyên chơi game, cấu hình cao, card đồ họa mạnh'),-- 1
(N'Văn phòng', N'Laptop phục vụ công việc văn phòng, gọn nhẹ, pin lâu, hiệu năng ổn định'),-- 2
(N'Sinh viên', N'Laptop giá rẻ, phù hợp nhu cầu học tập, di chuyển, thiết kế mỏng nhẹ'),-- 3
(N'Cao cấp', N'Dòng laptop cao cấp, hiệu năng mạnh, thiết kế sang trọng, màn hình chất lượng cao'),-- 4
(N'Thiết kế đồ họa', N'Dành cho người dùng chuyên thiết kế, xử lý hình ảnh, video, đồ họa 3D'); -- 5
go

INSERT INTO tblThuongHieu (TenTH, QuocGia, MoTa)
VALUES 
(N'Samsung', N'Hàn Quốc', N'Thương hiệu công nghệ nổi tiếng với thiết kế hiện đại và màn hình chất lượng'), --1
(N'Mac', N'Mỹ', N'Thương hiệu Apple, nổi bật với dòng MacBook chạy macOS, hiệu năng cao, thiết kế sang trọng'),--2
(N'ASUS', N'Đài Loan', N'Thương hiệu đa dạng từ gaming đến văn phòng, nổi bật với dòng ROG và Vivobook'),--3
(N'Lenovo', N'Trung Quốc', N'Thương hiệu phổ biến với dòng ThinkPad, IdeaPad, phù hợp doanh nghiệp và sinh viên'),--4
(N'Dell', N'Mỹ', N'Thương hiệu lâu đời, nổi bật với độ bền, hiệu năng ổn định, thiết kế chuyên nghiệp'),--5
(N'HP', N'Mỹ', N'Thương hiệu phổ biến với nhiều dòng laptop văn phòng, gaming, thiết kế hiện đại'),--6
(N'Acer', N'Đài Loan', N'Thương hiệu giá tốt, phù hợp sinh viên, văn phòng, có dòng Nitro cho gaming'),--7
(N'LG', N'Hàn Quốc', N'Thương hiệu nổi bật với dòng Gram siêu nhẹ, màn hình OLED chất lượng cao'),--8
(N'Gigabyte', N'Đài Loan', N'Thương hiệu chuyên về phần cứng và laptop gaming, nổi bật với AORUS và Aero');--9
go

--=============================================== Start insert Sản phẩm ===============================================

--INSERT INTO tblSanPham
--(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
-- CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
--VALUES
--(,N'',N'',,0,
--N'',
--N'',N'',N'',N'',N'',
--N'',N'',N'',N'',N'',
--N'',N'',)
--go
--INSERT into tblSanPham_DanhMuc
--(IDSP,MaDM)
--values
--()
--go
--INSERT into tblHinAnh
--(IDSP,HinhAnh)
--values
--()
--go
--=============================================== Samsung ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(1,N'Laptop Samsung Galaxy Chromebook Go XE340XDA-KA1VN',N'Samsung_01.png',5590000,0,
null,
N'Intel UHD Graphics',N'LPDDR4x',N'4GB',N'Onboard không hỗ trợ nâng cấp',N'32 GB e.MMC',
N'Màn hình chống chói',N'14 inches',N'1366 x 768 pixels',N'42.3 Wh (Giá trị điển hình)',
N'Windows 11 Pro',N'Intel Celeron N4500 (1.10 Ghz, tốc độ tối đa 2.80 Ghz 4 MB L3 Cache)',N'2x USB Type-C,
1x USB 3.2,
1x khe đọc thẻ MicroSD,
1x jack tai nghe/mic 3.5mm',4)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(1,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(1,N'Samsung_01_01.png'),
(1,N'Samsung_01_02.png'),
(1,N'Samsung_01_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(1,N'Laptop Samsung Galaxy Chromebook Go XE310XDA-KA1VN',N'Samsung_02.png',6790000,0,
null,
N'Intel UHD Graphics',N'LPDDR4x',N'4GB',N'Onboard không hỗ trợ nâng cấp',N'32 GB e.MMC',
N'Màn hình chống chói',N'11.6 inches',N'1366 x 768 pixels',N'40.2 Wh (Giá trị điển hình)',N'Windows 11 Pro',
N'Intel Celeron N4500 (1.10 Ghz, tốc độ tối đa 2.80 Ghz 4 MB L3 Cache)',N'1x USB Type-C,
1x USB 3.2,
1x jack tai nghe/mic 3.5mm,
1x khe đọc thẻ MicroSD',2)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(2,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(2,N'Samsung_02_01.png'),
(2,N'Samsung_02_02.png'),
(2,N'Samsung_02_03.png')
go
--=============================================== MAC ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(2,N'MacBook Air M4 13 inch 2025 10CPU 8GPU 16GB 256GB',N'Mac_01.png',25890000,0,
N'Apple MacBook Air 13 M4 10CPU 8GPU 16GB 256GB Sạc 70W tích hợp RAM 16GB và SSD 256GB, màn hình Liquid Retina 13,6 inch và thời lượng pin lên đến 18 giờ. 
Thiết bị hỗ trợ sạc nhanh 70W, một cổng MagSafe 3, hai cổng Thunderbolt 4 và kết nối Wi-Fi 6E. 
Máy sở hữu hệ thống âm thanh bốn loa cùng camera 12MP hỗ trợ Center Stage, đảm bảo trải nghiệm mượt mà và sắc nét.',
N'GPU 8 lõi,
Neural Engine 16 lõi,
Công nghệ dò tia tốc độ cao bằng phần cứng,
Băng thông bộ nhớ 120GB/s',null,N'16GB',null,N'256GB',
N'Màn hình Liquid Retina,
Có đèn nền LED,
Mật độ 224 pixel mỗi inch,
Độ sáng 500 nit,
Hỗ trợ một tỷ màu,
Dải màu rộng (P3),
Công nghệ True Tone',N'13.6 inches',N'2560 x 1664 pixels',N'Pin Li-Po 53.8 watt‑giờ tích hợp',N'macOS',
N'CPU 10 lõi với 4 lõi hiệu năng và 6 lõi tiết kiệm điện',N'Cổng sạc MagSafe 3,
Jack cắm tai nghe 3.5 mm,
Hai cổng Thunderbolt 4 (USB-C), hỗ trợ: Sạc / DisplayPort / Thunderbolt 4 (lên đến 40Gb/s) / USB 4 (lên đến 40Gb/s)',20)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(3,2),
(3,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(3,N'Mac_01_01.png'),
(3,N'Mac_01_02.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(2,N'MacBook Pro 16 M4 Max 16CPU 40GPU 48GB 1TB',N'Mac_02.png',99990000,10000000,
N'Macbook Pro 16 inch M4 Max 48GB 1TB được ưu ái trang bị CPU Apple M4 Max 16 lõi, hỗ trợ người dùng xử lý mượt mà mọi tác vụ nặng, 
từ đồ họa đến lập trình. Với RAM 48GB và ổ cứng SSD 1TB, thế hệ Macbook Pro M4 cao cấp này cho phép đa nhiệm nhanh chóng và lưu trữ dữ liệu thoải mái. 
Cùng với đó là màn hình Liquid Retina XDR 16 inch đạt độ sáng tối đa 1.600 nit, giúp hiển thị sắc nét và sống động, lý tưởng cho công việc sáng tạo chuyên nghiệp.',
N'40 lõi,
Neural Engine 16 lõi',null,N'48GB',null,N'1TB',
N'Màn hình Liquid Retina XDR,
XDR (Extreme Dynamic Range),
Độ sáng XDR: 1.000 nit ở chế độ toàn màn hình, độ sáng đỉnh 1.600 nit (chỉ nội dung HDR),
1 tỷ màu,
Dải màu rộng (P3),
Công nghệ True Tone,
Hỗ trợ tối đa bốn màn hình ngoài',N'16.2 inches',N'3456 x 2234 pixels',N'Pin Li-Po 100 watt-giờ',N'macOS',
N'Apple M4 Max 16 lõi với 12 lõi hiệu năng và 4 lõi tiết kiệm điện',N'Khe thẻ nhớ SDXC,
Cổng HDMI,
Jack cắm tai nghe 3.5 mm,
Cổng MagSafe 3,
Ba cổng Thunderbolt 5 (USB‑C) hỗ trợ: Sạc, DisplayPort, Thunderbolt 5 (lên đến 120Gb/s), Thunderbolt 4 (lên đến 40Gb/s), USB 4 (lên đến 40Gb/s)',21)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(4,2),
(4,4),
(4,5)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(4,N'Mac_02_01.png'),
(4,N'Mac_02_02.png'),
(4,N'Mac_02_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(2,N'Apple MacBook Air M2 2024 8CPU 8GPU 16GB 256GB',N'Mac_03.png',19790000,0,
N'Apple Macbook Air M2 2024 16GB 256GB thiết kế siêu mỏng 1.13cm, trang bị chip M2 8 nhân GPU, 16 nhân Neural Engine, RAM khủng 16GB, SSD 256GB, 
màn hình IPS Liquid Retina Display cùng hệ thống 4 loa cho trải nghiệm đỉnh cao.',
N'8 nhân GPU, 16 nhân Neural Engine',null,N'16GB',null,N'256GB',
N'Liquid Retina Display',N'13.6 inches',N'2560 x 1664 pixels',N'52,6 Wh',N'MacOS',
N'Apple M2 8 nhân',N'2 x Thunderbolt 3,
Jack tai nghe 3.5 mm,
MagSafe 3',11)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(5,2),
(5,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(5,N'Mac_03_01.png'),
(5,N'Mac_03_02.png'),
(5,N'Mac_03_03.png')
go
--=============================================== ASUS ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(3,N'Laptop ASUS ROG Strix G16 G615JMR-S5155W',N'ASUS_01.png',44990000,0,
N'Laptop ASUS ROG Strix G16 G615JMR-S5155W được tích hợp chip Intel Core i7-14650HX có xung nhịp lên đến 5.2GHz, RAM 32GB kết hợp ổ cứng lưu trữ 1TB PCIe. 
Chiếc laptop ASUS ROG Strix này còn sở hữu màn hình 16 inch với tốc độ quét 240Hz. 
Ngoài ra, dung lượng pin 90WHrs của máy cũng cho thời lượng hoạt động liên tục nhiều giờ.',
N'NVIDIA GeForce RTX 5060 8GB GDDR7',N'DDR5-5600 SO-DIMM',N'32GB',N'2x SO-DIMM',N'1TB PCIe 4.0 NVMe M.2 SSD',
N'Độ sáng 500nits,
Độ phủ màu DCI-P3 100%,
Màn hình chống chói,
G-Sync,
ROG Nebula Display,
Dolby Vision HDR,
ROG intelligent cooling',N'16 inches',N'2560 x 1600 (WQXGA)',N'90WHrs, 4S1P, 4-cell Li-ion',N'Windows 11 Home',
N'Intel Core i7 14650HX 2.2 GHz (30MB Cache, up to 5.2 GHz, 16 lõi, 24 luồng)',N'1x LAN RJ45,
1x Thunderbolt 4 hỗ trợ DisplayPort / Sạc / G-SYNC (40Gbps),
1x USB 3.2 Gen 2 Type-C hỗ trợ DisplayPort / Sạc (10Gbps),
3x USB 3.2 Gen 2 Type-A (10Gbps),
1x HDMI 2.1 FRL,
1x Giắc cắm âm thanh kết hợp 3.5mm',6)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(6,1),
(6,4)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(6,N'ASUS_01_01.png'),
(6,N'ASUS_01_02.png'),
(6,N'ASUS_01_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(3,N'Laptop ASUS Vivobook 16 A1607QA-MB067WS',N'ASUS_02.png',15990000,0,
N'Laptop ASUS Vivobook 16 A1607QA-MB067WS Snapdragon được trang bị CPU Snapdragon X X1 26 100 cao cấp, có chip AI Qualcomm Hexagon NPU hiệu suất cao. 
Thiết bị sở hữu màn hình rộng 16 inches, tần số quét 60Hz mang lại hình ảnh sắc nét. Với ngoại hình thanh lịch, 
sản phẩm laptop ASUS Vivobook này là lựa chọn lý tưởng cho sinh viên và nhân viên văn phòng.',
N'Qualcomm Adreno GPU',N'LPDDR5X Onboard',N'16GB',null,N'512GB M.2 NVMe PCIe 4.0 SSD',
N'Độ sáng 300nits,
Độ phủ màu 45% NTSC,
Màn hình chống chói',N'16 inches',N'1920 x 1200 pixels (WUXGA)',N'50WHrs, 3S1P, 3-cell Li-ion',N'Windows 11 Home',
N'Snapdragon X X1 26 100 (30MB Cache, up to 2.97GHz, 8 lõi, 8 luồng)',N'2x USB 3.2 Gen 1 Type-A (tốc độ dữ liệu lên đến 5Gbps),
2x USB 4.0 Gen 3 Type-C hỗ trợ hiển thị/cung cấp điện (tốc độ dữ liệu lên đến 40Gbps),
1x HDMI 2.1 TMDS,
1x Giắc cắm âm thanh kết hợp 3.5mm',8)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(7,2),
(7,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(7,N'ASUS_02_01.png'),
(7,N'ASUS_02_02.png'),
(7,N'ASUS_02_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(3,N'Laptop ASUS Vivobook Go 14 E1404FA-EB482W',N'ASUS_03.png',11990000,0,
N'Laptop ASUS VivoBook Go 14 E1404FA-EB482W sở hữu màn hình 14 inch viền mỏng, bộ vi xử lý AMD Ryzen™ 5, RAM 16GB LPDDR5 và ổ cứng SSD 512GB tốc độ cao. 
Sản phẩm có trọng lượng chỉ 1,38 kg, lý tưởng để mang theo khi học tập, làm việc. 
Laptop này mỏng nhẹ tầm trung nổi bật nhờ thiết kế hiện đại và tính năng vượt trội trong tầm giá.',
N'AMD Radeon Graphics',N'LPDDR5 Onboard',N'16GB',null,N'512GB M.2 NVMe PCIe 3.0 SSD',
N'Độ sáng 250 nits,
Độ phủ màu 45% NTSC,
Màn hình chống chói',N'14 inches',N'1920 x 1080 pixels (FullHD)',N'42WHrs, 3S1P, 3-cell Li-ion',N'Windows 11 Home',
N'AMD Ryzen 5 7520U 2.8GHz (6MB Cache, up to 4.3GHz, 4 lõi, 8 luồng)',N'1x USB 2.0 Type-A (tốc độ dữ liệu lên đến 480Mbps),
1x USB 3.2 Gen 1 Type-A (tốc độ dữ liệu lên đến 5Gbps),
1x USB 3.2 Gen 1 Type-C (tốc độ dữ liệu lên đến 5Gbps),
1x HDMI 1.4,
1x Jack âm thanh kết hợp 3.5mm,
1x DC-in',3)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(8,2),
(8,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(8,N'ASUS_03_01.png'),
(8,N'ASUS_03_02.png'),
(8,N'ASUS_03_03.png')
go
--=============================================== Lenovo ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(4,N'Laptop Lenovo IdeaPad Slim 3 14IRH10 83K00008VN',N'Lenovo_01.png',14990000,0,
N'Laptop Lenovo IdeaPad Slim 3 14IRH10 83K00008VN với chip xử lý Intel Core i5-13420H có 8 nhân và 12 luồng, đảm bảo hiệu năng mạnh mẽ cho đa nhiệm. 
Cùng với đó, bộ nhớ RAM 16GB DDR5-4800MHz và SSD 512GB PCIe 4.0 mang lại tốc độ phản hồi nhanh chóng. 
Màn hình 14 inch WUXGA IPS 300 nits sắc nét và pin 60Wh, giúp duy trì trải nghiệm ổn định và liền mạch.',
N'Intel UHD Graphics',N'DDR5-4800',N'16GB',N'2 khe',N'512GB SSD M.
2 2242 PCIe 4.0x4 NVMe',
N'Độ sáng 300nits,Màn hình chống chói,Độ phủ màu 45% NTSC',N'14 inches',N'1920 x 1200 pixels (WUXGA)',N'60Wh (Đầu tròn 65W (3 chân)',N'Windows 11 Home Single Language, English',
N'Intel Core i5-1,
3420H, 8 lõi (4P + 4E) / 12 luồng, P-core 2.1 / 4.6GHz, E-core 1.5 / 3.4GHz, 12MB',N'2x USB-A (USB 5Gbps / USB 3.2 Gen 1),
1x USB-C (USB 5Gbps / USB 3.2 Gen 1), với USB PD 3.0 và DisplayPort 1.2,
1x HDMI 1.4,
1x giắc cắm kết hợp tai nghe / micrô (3,5 mm),
1x đầu đọc thẻ SD,
1x đầu nối nguồn',5)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(9,2),
(9,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(9,N'Lenovo_01_01.png'),
(9,N'Lenovo_01_02.png'),
(9,N'Lenovo_01_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(4,N'Laptop Lenovo LOQ 15ARP9 83JC00M3VN',N'Lenovo_02.png',22190000,5000000,
N'Laptop Lenovo LOQ 15ARP9 83JC00M3VN mang đến hiệu năng mạnh mẽ nhờ bộ vi xử lý AMD Ryzen 5 7235HS, kết hợp cùng với RAM 16GB DDR5 và SSD 1TB PCIe 4.0. 
Đi kèm là NVIDIA GeForce RTX 3050 6GB, giúp xử lý mượt mà các ứng dụng đồ họa và game. 
Thiết bị có màn hình 15.6 inch FHD cùng tần số quét 144Hz, mang lại hình ảnh chi tiết, sắc nét.',
N'NVIDIA GeForce RTX 3050 6GB GDDR6, Boost Clock 1732MHz, TGP 95W',N'DDR5-4800',N'16GB',N'2 khe',N'1TB SSD M.2 2242 PCIe 4.0x4 NVMe',
N'Độ sáng 300nits,
Màn hình chống chói,
Độ phủ màu 100% sRGB 
G-SYNC',N'15.6 inches',N'1920 x 1080 pixels (FullHD)',N'60Wh, 170W Slim Tip (3-pin)',N'Windows 11 Home Single Language, English',
N'AMD Ryzen 5 7235HS (4 lõi / 8 luồng, 3.2 / 4.2GHz, 2MB L2 / 8MB L3)',N'3x USB-A (5Gbps / USB 3.2 Gen 1),
1x USB-C (10Gbps / USB 3.2 Gen 2), với Lenovo PD 140W và DisplayPort 1.4,
1x HDMI 2.1, lên đến 8K/60Hz,
1x Giắc cắm kết hợp tai nghe/micrô (3.5mm),
1x Ethernet (RJ-45),
1x Đầu nối nguồn',20)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(10,1),
(10,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(10,N'Lenovo_02_01.png'),
(10,N'Lenovo_02_02.png'),
(10,N'Lenovo_02_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(4,N'Laptop Lenovo IdeaPad Slim 5 OLED 14AKP10 83HX001JVN',N'Lenovo_03.png',25990000,2000000,
N'Laptop Lenovo IdeaPad Slim 5 14AKP10 83HX001JVN Ryzen AI 7 mang màu xám tinh tế, sở hữu màn hình 14 inch đạt chuẩn 100% DCI-P3,
hiển thị màu sắc chân thực. Máy trang bị vi xử lý AMD Ryzen AI 7 350, kết hợp RAM 32GB, ổ cứng SSD 1TB cho khả năng đa nhiệm ấn tượng và lưu trữ lớn. 
Laptop có âm thanh Dolby Audio và hỗ trợ phím Copilot AI.',
N'AMD Radeon 860M Graphics',N'DDR5-5600',N'32GB',N'2 khe',N'1TB SSD M.2 2242 PCIe 4.0x4 NVMe',
N'Độ sáng 400nits Glossy,
Độ phủ màu 100% DCI-P3,
DisplayHDR True Black 500',N'14 inches',N'1920 x 1200 pixels (WUXGA)',N'60Wh (65W USB-C Slim (Wall-mount))',N'Windows 11 Home Single Language, English',
N'AMD Ryzen AI 7 350 (8 lõi / 16 luồng, 2.0 / 5.0GHz, 8MB L2 / 16MB L3)',N'1x USB-A (5Gbps / 3.2 Gen 1),
1x USB-A (5Gbps / 3.2 Gen 1), Luôn bật,
2x USB-C (10Gbps / 3.2 Gen 2), với USB PD 3.0 và DisplayPort 1.4,
1x HDMI 2.1, lên đến 4K/60Hz,
1x giắc cắm kết hợp tai nghe / micrô (3.5 mm),
1x đầu đọc thẻ nhớ microSD',27)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(11,2)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(11,N'Lenovo_03_01.png'),
(11,N'Lenovo_03_02.png'),
(11,N'Lenovo_03_03.png')
go
--=============================================== Dell ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(5,N'Laptop Dell Inspiron 15 3520 JYM17',N'Dell_01.png',8790000,0,
N'Laptop Dell Inspiron 15 3520 JYM17 gọn nhẹ với kích thước 358.5 x 235.56 x 22.47 mm, trọng lượng máy 1.66kg cùng chất liệu carbon có độ bền bỉ cao. 
Sản phẩm sở hữu RAM DDR4 8GB, CPU Intel Core thế hệ 12 i3-1215U, SSD dung lượng 512GB. Màn hình 15.6 inches, 
tấm nền IPS với tần số 120Hz mang lại không gian làm việc, học tập, giải trí rộng rãi.',
N'Intel UHD Graphics',N'DDR42 khe',N'8GB',null,N'1 Slot HDD Tối đa 1TB',
N'Độ phủ màu NTSC 45%,
Màn hình chống chói',N'15.6 inches',N'1920 x 1080 pixels (FullHD)',N'41Wh , 3Cell',N'Free OS',
N'Intel Core i3-1215U thế hệ thứ 12 / 6 nhân 8 luồng / 1.20GHz to 4.40 GHz',N'1x Đầu nối nguồn,
1x HDMI 1.4,
2x USB 3.2 Gen 1,
1x Khe cắm thẻ SD,
1x USB 2.0,
1x Cổng tai nghe',8)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(12,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(12,N'Dell_01_01.png'),
(12,N'Dell_01_02.png'),
(12,N'Dell_01_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(5,N'Laptop Dell Vostro 3530 2H1TPI5',N'Dell_02.png',13890000,0,
N'Laptop Dell Vostro 3530 2H1TPI5 16GB sử dụng chip Intel Core i5-1334U với 10 nhân, 12 luồng và xung nhịp cực đại 4,6GHz, 
giúp xử lý mượt mà mọi tác vụ. Mẫu laptop Dell Vostro này trang bị tới 16GB RAM DDR4 và ổ cứng SSD 512GB. 
Màn hình 15.6 inch Full HD 120Hz cho hình ảnh sắc nét và trải nghiệm mượt mà.',
N'Intel UHD Graphics',N'DDR4 2666 MHz',N'16GB',N'2 khe (2x 8GB, nâng cấp tối đa 16GB)',N'512GB SSD (1 Slot SSD Tối đa 1TB)',
N'Góc nhìn rộng (WVA),
Độ phủ màu NTSC 45%,
Màn hình chống chói',N'15.6 inches',N'1920 x 1080 pixels (FullHD)',N'41Wh , 3Cell',N'Free OS',
N'Intel Core i5-1334U thế hệ thứ 13 / 10 nhân 12 luồng / 0.9 GHz to 4.6 GHz, 12MB',N'1x Đầu nối nguồn,
1x HDMI 1.4,
1x USB 3.2 Gen 1,
1x Khe cắm thẻ SD,
1x USB 2.0,
1x Cổng tai nghe 3.5mm,
1x Cổng Lan,
1x Type C',9)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(13,2),
(13,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(13,N'Dell_02_01.png'),
(13,N'Dell_02_02.png'),
(13,N'Dell_02_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(5,N'Laptop Dell Inspiron 14 5441 N4O10441W1',N'Dell_03.png',28440000,1000000,
N'Laptop Dell Inspiron 14 5441 N4O10441W1 được trang bị dung lượng RAM 16GB tốc độ cao và ổ SSD 1TB, đảm bảo khả năng đa nhiệm và lưu trữ thoải mái. 
Laptop sở hữu hiệu suất xử lý mượt mà nhờ bộ vi xử lý Snapdragon X Plus. 
Màn hình 14 inch FHD+ với khả năng giảm chói mang đến trải nghiệm công nghệ tiên tiến.',
N'Qualcomm Adreno',N'LPDDR5X 8448MT/s',N'16GB',N'Onboard không nâng cấp',N'Ổ cứng thể rắn M.2 PCIe NVMe 1TB',
N'Màn hình chống chói,
Độ phủ màu 45% NTSC,
Độ sáng 300nits',N'14 inches',N'1920 x 1200 pixels (FullHD+)',N'3-cell, 54 Wh, lithium-ion',N'Windows 11 Home, Copilot+ PC Microsoft Office Home 2024 + Microsoft 365 Basic 1 year subscription',
N'Snapdragon X Plus X1P-64-100, 10 cores up to 3.4GHz, NPU up to 45 TOPS',N'1x USB 3.2 Gen 1 (5 Gbps),
2x USB Type-C đầy đủ chức năng (40 Gbps, Power Delivery và DisplayPort),
1x Tai nghe (kết hợp tai nghe và micrô)',12)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(14,5)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(14,N'Dell_03_01.png'),
(14,N'Dell_03_02.png'),
(14,N'Dell_03_03.png')
go
--=============================================== HP ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(6,N'Laptop HP Victus 16-R0376TX AY8Z2PA',N'HP_01.png',24990000,2000000,
N'Laptop HP Victus 16 R0376TX AY8Z2PA sở hữu chip xử lý Intel Core i7 13700HX cùng VGA RTX 3050 6GB để có được trải nghiệm chơi game, làm việc hiệu quả. 
Mẫu HP Victus này còn được trang bị màn hình 16 inch FHD 165Hz giúp tái tạo hình ảnh sắc nét, mượt mà. 
Kèm theo đó là thiết kế bền bỉ, hiện đại để có thể sử dụng ở nhiều không gian.',
N'NVIDIA GeForce RTX 3050 Laptop GPU (6 GB GDDR6 dedicated)',N'DDR5-4800 MT/s',N'16GB',N'2 khe (2 x 8 GB)',N'512 GB PCIe Gen4 NVMeTM M.2 SSD',
N'Độ phủ màu 100% sRGB,
Độ sáng 300 nits,
Thời gian phản hồi 7 ms,
Ánh sáng xanh thấp',N'16.1 inches',N'1920 x 1080 pixels (FullHD)',N'4-cell, 70 Wh Li-ion polymer,
Bộ đổi nguồn AC thông minh 200 W,
Hỗ trợ sạc pin nhanh: khoảng 50% trong 30 phút',N'Windows 11 Home Single Language',
N'Intel Core i7-13700HX (up to 5.0 GHz with Intel Turbo Boost Technology, 30 MB L3 cache,16 lõi, 24 luồng)',N'1x USB Type-A (HP Sleep and Charge),
1x USB Type-C (sạc nhanh, DisplayPort 1.4, HP Sleep and Charge),
2x USB Type-A,
1x cổng HDMI 2.1,
1x RJ-45,
1x bộ chuyển đổi điện xoay chiều thông minh,
1x cổng kết hợp tai nghe/micrô',22)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(15,1),
(15,2),
(15,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(15,N'HP_01_01.png'),
(15,N'HP_01_02.png'),
(15,N'HP_01_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(6,N'Laptop HP 14-DQ2055WM 39K15UA',N'HP_02.png',10000000,0,
null,
N'Intel UHD Graphics',N'DDR4 2666 MHz',N'4GB',N'1 x 4 GB, 1 khe cắm hỗ trợ tối đa 8GB',N'256 GB PCIe NVMe M.2 SSD',
N'Màn hình chống chói,
Độ sáng 250 nits,
Độ phủ màu 45% NTSC',N'14 inches',N'1920 x 1080 pixels (FullHD)',N'3-cell, 41 Wh Li-ion',N'Windows 10 Home SL',
N'Intel Core i3-1115G4',N'1x USB Type-C 5 Gbps (chỉ hỗ trợ truyền dữ liệu, không hỗ trợ sạc hay màn hình ngoài),
2x USB Type-A 5 Gbps,
1x chấu thông minh AC,
1x HDMI 1.4b,
1x cổng kết hợp tai nghe/micrô',7)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(16,3)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(16,N'HP_02_01.png'),
(16,N'HP_02_02.png'),
(16,N'HP_02_03.png')
go

--=============================================== Acer ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(7,N'Laptop Acer Aspire Lite 16 Gen 2 AL16-52P-572A',N'Acer_01.png',13990000,0,
N'Laptop Acer Aspire Lite 16 Gen 2 AL16-52P-572A được trang bị con chip Intel Core i5-1334U cùng dung lượng RAM 16GB và ổ cứng SSD dung lượng 512GB. 
Màn hình laptop kích thước 16 inch với tấm nền IPS 1920x1200 pixels và độ sáng 300 nits. 
Mẫu laptop Acer Aspire này còn hỗ trợ Wifi 6 và các cổng USB Type-C, USB Type-A, HDMI, jack 3.5 mm và khe microSD.',
N'Intel Iris Xe Graphics',N'DDR5 4800 MT/s',N'16GB',N'2 khe (1x 6GB, nâng cấp tối đa 64GB)',N'512GB PCIe NVMe SSD (Nâng cấp tối đa 2TB SSD',
N'Độ sáng 300 nits,
Độ phủ màu NTSC 45%,
"Acer ComfyView LED-backlit TFT LCD,
Góc nhìn rộng lên đến 170 độ',N'16 inches',N'1920 x 1200 pixels (FullHD+)',N'58Whr 3-cell 65W PD Type-C Adapter',N'Windows 11 Home SL',
N'Intel Core i5-1334U (10 lõi / 12 luồng, 3.4 GHz - 4.6 GHz, 12 MB Intel Smart Cache)',N'1x USB Type-C (USB 3.2 Gen 2 (up to 10 Gbps) / DisplayPort / Sạc),
3x USB-A 3.2 Gen 1,
Khe thẻ nhớ microSD lên đến 512 GB (tương thích SDXC, tương thích exFAT),
Cổng HDMI 1.4 hỗ trợ HDCP,
Giắc cắm tai nghe/loa 3.5 mm, hỗ trợ tai nghe có micrô',15)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(17,2),
(17,3),
(17,5)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(17,N'Acer_01_01.png'),
(17,N'Acer_01_02.png'),
(17,N'Acer_01_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(7,N'Laptop Gaming Acer Nitro V 15 ProPanel ANV15-41-R7AP',N'Acer_02.png',17390000,0,
N'Laptop gaming Acer Nitro V 15 Propanel ANV15-41-R7AP sở hữu card đồ họa NVIDIA GeForce RTX 2050 4GB GDDR6 VRAM kết hợp cùng AMD Ryzen 5 7535HS ấn tượng. 
Ổ cứng SSD 512GB, RAM DDR5 16GB mượt mà, màn hình 15.6 inch Full HD với tần số quét 180Hz. 
Mẫu laptop Acer Nitro này sở hữu thiết kế hiện đại, cổng kết nối đa dạng và hệ thống tản nhiệt hiệu quả.',
N'NVIDIA GeForce RTX 2050 4GB GDDR6 VRAM',N'DDR5 4800 MT/s',N'16GB',N'2 khe (2 x 8GB)',N'512GB PCIe NVMe SSD, (Nâng cấp tối đa 4TB PCIe Gen4 NVMe SSD​)',
N'Độ sáng 300nits,
Độ phủ màu 100% sRGB,
Acer ComfyVie,
Màn hình LCD TFT có đèn nền LED,
Góc nhìn rộng lên đến 170 độ',N'15.6 inches',N'1920 x 1080 pixels (FullHD)',N'57Whr 4-cell Adapter: 135W AC adapter',N'Windows 11 Home Single Language',
N'AMD Ryzen 5 7535HS (6 lõi, 12 luồng, 3.3GHz, 4.55GHz, 3MB L2 cache, 16MB L3 cache)',N'1x USB Type-C,
3x USB Standard A,
1x Cổng HDMI 2.1 hỗ trợ HDCP,
1x Giắc cắm tai nghe/loa 3,5 mm, hỗ trợ tai nghe có micrô tích hợp,
1x Cổng Ethernet (RJ-45),
1x Giắc cắm DC-in cho bộ đổi nguồn AC',37)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(18,1)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(18,N'Acer_02_01.png'),
(18,N'Acer_02_02.png'),
(18,N'Acer_02_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(7,N'Laptop Acer Gaming Nitro Lite 16 NL16-71G-71UJ',N'Acer_03.png',23590000,0,
N'Laptop Acer Gaming Nitro Lite 16 NL16-71G-71UJ sở hữu CPU Intel Core i7-13620H mạnh mẽ, hỗ trợ xử lý nhanh mọi tác vụ từ chơi game đến thiết kế đồ họa. 
RAM DDR5 tốc độ cao nâng khả năng đa nhiệm, giúp khách hàng chuyển đổi mượt mà giữa các ứng dụng. 
Mẫu laptop Acer Nitro này còn được tích hợp VGA RTX 3050 để mang đến chất lượng hình ảnh sống động, sắc nét.',
N'NVIDIA GeForce RTX 3050 với 6 GB VRAM GDDR6 chuyên dụng, hỗ trợ 2560 lõi NVIDIA CUDA',N'DDR5 Up to 4800 MT/s',N'16GB',
N'1 RAM Onboard + 1 khe RAM rời (Nâng cấp lên tối đa 56GB (8GB Onboard + 48GB 1 thanh RAM rời))',N'512GB PCIe NVMe SSD (Nâng cấp tối đa 2TB)',
N'Độ phủ màu NTSC 45%,
Màn hình LCD TFT đèn nền LED ComfyView của Acer,
Góc nhìn rộng lên đến 170 độ,
Độ sáng 300nits',N'16 inches',N'1920 x 1200 pixels (FullHD+)',N'53Wh 3-cell Li-ion battery,
100W Type C adapter',N'Windows 11 Home Single Language',
N'Intel Core i7-13620H (10 lõi / 16 luồng / Tần số Turbo tối đa của E-core : 3.6 GHz / Tần số Turbo tối đa của P-core : 4.9 GHz / 24 MB Intel Smart Cache)',
N'1x USB Type-C,
2x USB Standard-A,
Giắc cắm tai nghe/loa 3,5 mm, hỗ trợ tai nghe có micrô tích hợp,
Cổng HDMI 2.1 hỗ trợ HDCP,
Cổng Ethernet (RJ-45)',2)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(19,1),
(19,2)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(19,N'Acer_03_01.png'),
(19,N'Acer_03_02.png'),
(19,N'Acer_03_03.png')
go
--=============================================== LG ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(8,N'Laptop LG Gram 2024 Pro 16Z90SP-K.AH75A5',N'LG_01.png',51990000,1500000,
N'Laptop LG Gram 2024 Pro 16Z90SP-K.AH75A5 mang lại hiệu suất xử lý vượt trội với CPU Intel Core Ultra 7 155H kết hợp thông số dung lượng bộ nhớ 16GB. 
Khả năng hiển thị cũng được nâng lên tối đa với màn hình OLED 16 inch với dải màu DCI-P3 99% và công nghệ chống chói. 
Bên cạnh đó, LG Gram 2024 Pro cũng được trang bị đầy đủ cổng giao tiếp với Wifi 6E tiên tiến.',
N'Intel Arc Graphics',N'LPDDR5X 7467MHz Onboard',N'16GB',N'2 khe (8GB + 8GB)',N'512GB M.2(2280) Dual SSD slots, Gen 4.0 - trống 1 khe',
N'Tỉ lệ 16:10,
Độ phủ màu DCI-P3 99%,
Màn hình chống chói,
Độ sáng 400nit,
Thời gian phản hồi 0.2ms',N'16 inches',N'2880 x 1800 pixels',N'77 Wh Li-Ion (GM), 90Wh Li-Ion (PM)',N'Windows 11 Home',
N'Intel Core Ultra 7 155H',N'HDMI (4K@60Hz),
2x USB 3.2 Gen2x1,
2x USB 4 Gen3x2 Type C (Sạc, Display Port, Thunderbolt 4),
4Pole Headset, US type,
10/100 or Gigabit with RJ45 Gender (Option)',5)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(20,2),
(20,4),
(20,5)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(20,N'LG_01_01.png'),
(20,N'LG_01_02.png'),
(20,N'LG_01_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(8,N'Laptop LG Gram 2024 2in1 14T90S-G.AH55A5',N'LG_02.png',44000000,0,
N'Laptop LG Gram 2024 2in1 14T90S-G.AH55A5 sở hữu cấu hình với bộ vi xử lý Intel® Core™ Ultra 5 125H và đồ họa Intel® Arc™, 
mang lại hiệu suất siêu ổn định. Máy được trang bị 16GB RAM LPDDR5X, ổ cứng SSD 512GB NVMe Gen4, 
mang lại tốc độ xử lý nhanh và không gian lưu trữ lớn. 
Màn hình cảm ứng IPS 14 inch WUXGA (1920 x 1200) với tỷ lệ 16:10 cùng dải màu DCI-P3 99% cho hình ảnh sắc nét và sống động. 
Máy với trọng lượng nhẹ và đạt chuẩn độ bền quân sự MIL-STD-810H, đáp ứng tốt nhu cầu di động và độ bền bỉ.',
N'Intel Arc Graphics',N'LPDDR5X 7467MHz Onboard',N'16GB',N'2 khe (8GB +8GB)',N'512GB M.2(2280) Dual SSD slots, Gen 4.0 - trống 1 khe',
N'Tỉ lệ 16:10,
Độ phủ màu DCI-P3 99%,
Màn hình chống chói,
Độ sáng 350nit',N'14 inches',N'1920 x 1200 pixels (WUXGA)',N'72 Wh Li-Ion',N'Windows 11 Home',
N'Intel Core Ultra 5 125H',N'HDMI (4K@60Hz),
1x USB4 Gen 3x2 Type C(USB PD & Intel Thunderbolt 4),
1x USB3.2 Gen 2x1 Type A,
4Pole Headset, US type,
10/100 with RJ45 adapter (Option)',21)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(21,2),
(21,4),
(21,5)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(21,N'LG_02_01.png'),
(21,N'LG_02_02.png'),
(21,N'LG_02_03.png')
go
--=============================================== Gigabyte ===============================================
INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(9,N'Laptop Gigabyte G6 MF-H2PH853KH',N'Gigabyte_01.png',22690000,500000,
N'Laptop Gigabyte G6 MF-H2PH853KH là mẫu laptop Gaming 16 inch trang bị vi xử lý Intel Core i7-13620H, 
VGA rời NVIDIA GeForce RTX 4050 và RAM DDR5 16GB. Sản phẩm sở hữu màn hình tần số quét 165Hz, hệ thống tản nhiệt tối ưu cho hiệu suất ổn định.
Với trọng lượng khoảng 2.279kg, máy hướng đến người cần thiết bị đa năng để làm việc và học tập.',
N'NVIDIA GeForce RTX 4050 (6GB of GDDR6 SDRAM, Bus Width: 96- bit),
Intel UHD Graphics',N'DDR5 - 4800MHz',N'16GB',N'2 khe (2 x 8GB, nâng cấp tối đa 64GB)',N'512GB SSD1 PCIe (M.2 2280),
2x M.2 SSD slots (Supports 2x PCIe NVMe M.2 SSD, Up to 4TB)',
N'Màn hình chống chói,
Độ phủ màu 45% NTSC',N'16 inches',N'1920 x 1200 pixels (FullHD+)',N'4 Cell Int (54Wh)',N'Windows 11 Home Single Language 64-bit',
N'Intel Core i7-13620H (3.6 GHz - Up to 4.9 GHz, 10 lõi / 16 luồng, 24Mb Cache)',N'1 x USB 2.0 Type-A,
1 x USB 3.2 Gen 1 Type-A,
2 x USB 3.2 Gen 2 Type-C,
1 x HDMI,
1 x Mini DP,
1 x RJ45 (LAN),
1 x Microphone jack,
1 x Headphone/Microphone combo audio jack,
1 x SSD2 PCIe (M.2 2280)',30)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(22,1)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(22,N'Gigabyte_01_01.png'),
(22,N'Gigabyte_01_02.png'),
(22,N'Gigabyte_01_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(9,N'Laptop Gigabyte Gaming A16 GA6H-CMHH2VN893SH',N'Gigabyte_02.png',22490000,0,
N'Laptop Gigabyte Gaming A16 GA6H-CMHH2VN893SH sử dụng CPU Intel Core i5-13420H với xung nhịp tối đa 4.6GHz và card đồ họa rời RTX 4050 6GB mạnh mẽ. 
Máy được trang bị RAM DDR5 16GB hỗ trợ nâng cấp tối đa 64GB, đi cùng ổ SSD 512GB chuẩn Gen4x4. 
Màn hình laptop Gigabyte sở hữu tấm nền IPS 16 inch với tần số quét 165Hz.',
N'NVIDIA GeForce RTX 4050 (6GB of GDDR6 SDRAM, Bus Width: 96),
Intel UHD Graphics',N'DDR5 5200MHz',N'16GB',N'2 khe (1 x 16GB, hỗ trợ nâng cấp tối da 64GB)',N'512GB SSD1 PCIe (M.2 2280) Gen4x4,
2x M.2 SSD slots (Supports 2x PCIe NVMe M.2 SSD, Up to 4TB)',
N'Màn hình chống chói,
Độ phủ màu 45% NTSC',N'16 inches',N'1920 x 1200 pixels (FullHD+)',N'4 Cell Int (76.1Wh)',N'Windows 11 Home Single Language 64-bit',
N'Intel Core i5-13420H (8 lõi) - Max Turbo Frequency: 4.60 GHz',N'1 x USB 2.0 Type-A,
2 x USB 3.2 Gen 1 Type-A,
1 x USB 3.2 Gen 1 Type-C (hỗ trợ Power Delivery/DisplayPort),
1 x HDMI, 1 x RJ45 (LAN),
1 x giắc cắm âm thanh kết hợp Tai nghe/Micrô,
1 x SSD2 PCIe (M.2 2280)',12)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(23,1)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(23,N'Gigabyte_02_01.png'),
(23,N'Gigabyte_02_02.png'),
(23,N'Gigabyte_02_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(9,N'Laptop Gigabyte AERO X16 EG61H-X161VH93VNC64AH',N'Gigabyte_03.png',36990000,0,
N'Laptop Gigabyte Aero X16 EG61H-X161VH93VNC64AH Ryzen AI 7 tích hợp CPU AMD Ryzen AI 7 350, GPU RTX 5060 và RAM 32GB đem đến trải nghiệm đa nhiệm vượt trội. 
Mẫu laptop AI này cung cấp chất lượng hiển thị chuẩn xác trên màn hình 16 inch WQXGA. 
Trọng lượng máy chỉ 1.99kg giúp người dùng thuận tiện di chuyển và sử dụng linh hoạt hằng ngày.',
N'NVIDIA GeForce RTX 5060 (8GB of GDDR7 SDRAM, Bus Width: 128- bit),
AMD Radeon Graphics',N'DDR5 - 5600MHz',N'32GB',N'2 khe (2 x 16GB, tối đa 64GB)',N'1TB SSD1 PCIe (M.2 2280) 2x M.2 SSD slots (Supports 2x PCIe NVMe M.2 SSD, Up to 4TB)',
N'Màn hình chống chói,
Độ sáng 400nits (typical),
Độ phủ màu sRGB 100%,
Pantone Validated,
Ánh sáng xanh thấp của TÜV Rheinland',N'16 inches',N'2560 x 1600 (WQXGA)',N'Li Polymer 76Wh',N'Windows 11 Home Single Language 64-bit',
N'AMD Ryzen Al 7 350 (8 x 2.00 GHz) - Max. Boost Clock: Up to 5.00 GHz',N'1 x USB 2.0 Type-A,
2 x USB 3.2 Gen 1 Type-A,
1 x USB 4 Type-C (support Power Delivery/DisplayPort),
1 x HDMI,
1 x RJ45 (LAN),
1 x Headphone/Microphone combo audio jack,
1 x SSD2 PCIe (M.2 2280)',23)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(24,1),
(24,2)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(24,N'Gigabyte_03_01.png'),
(24,N'Gigabyte_03_02.png'),
(24,N'Gigabyte_03_03.png')
go

INSERT INTO tblSanPham
(MaTH, TenSP, AnhDaiDienSP, Gia, GiamGia, DacDiemNoiBat, CardDoHoa, LoaiRAM, DungLuongRAM, SoKheRAM, OCung,
 CongNgheManHinh,KichThuocManHinh, DoPhanGiaiManHinh, Pin, HeDieuHanh,LoaiCPU, CongGiaoTiep, SoLuongTonKho)
VALUES
(9,N'Laptop Gigabyte AORUS Master 16 AM6H-BYHC5VNE64SH',N'Gigabyte_04.png',80990000,2000000,
N'Laptop Gigabyte AORUS Master 16 AM6H-BYHC5VNE64SH mang lại hiệu năng mạnh mẽ với Intel Core Ultra 9 275HX và GPU NVIDIA GeForce RTX 5080 16GB GDDR7. 
Máy có màn hình OLED 16 inch độ phân giải 2.5K 240Hz. Bộ nhớ RAM 32GB cùng ổ cứng 1TB, giúp đa nhiệm mượt mà. 
Mẫu laptop Gigabyte này có độ mỏng nhẹ cao và tích hợp nhiều cổng kết nối.',
N'NVIDIA GeForce RTX 5080 16GB GDDR7',N'DDR5 5600Mhz SO-DIMM',N'32GB',N'4 khe (2x 16GB, nâng cấp tối đa 128GB)',N'1TB  PCIe Gen4x4 (1x slot support PCIe Gen5)',
N'Độ phủ màu DCI-P3 100%,
Độ sáng 500nits,
Độ tương phản 1,000,000:1',N'16 inches',N'2560 x 1600 (WQXGA)',N'99Wh',N'Windows 11',
N'Intel Core Ultra 9 275HX (36MB Cache, up to 5.4 GHz, 24 lõi, 24 luồng)',N'Trái:
1 x DC in,
1 x RJ-45,
1 x HDMI 2.1,
1 x Type-A,
1 x Type-C với Thunderbolt 5 (USB4, DP 2.1 và Sạc)
Phải:
1 x Type-A,
1 x Type-C với Thunderbolt 4 (USB4, DP 1.4 và Sạc),
1 x MicroSD,
1 x Giắc cắm âm thanh',10)
go
INSERT into tblSanPham_DanhMuc
(IDSP,MaDM)
values
(25,1),
(25,4)
go
INSERT into tblHinAnh
(IDSP,HinhAnh)
values
(25,N'Gigabyte_04_01.png'),
(25,N'Gigabyte_04_02.png'),
(25,N'Gigabyte_04_03.png'),
(25,N'Gigabyte_04_04.png')
go
--=============================================== End insert Sản phẩm ===============================================


--=============================================== Start insert Đơn hàng ===============================================
-- Đơn hàng 1: Người dùng IDND = 2 (Giả sử tên Nguyễn Văn B)
INSERT INTO tblDonHang (IDND, TenNguoiNhan, SDTNguoiNhan, EmailNguoiNhan, DiaChiGiaoHang, TongTien, GhiChu, TrangThaiDH, PhiVanChuyen)
VALUES (2, N'Nguyễn Văn B', '0909123456', 'nguyenvanb@gmail.com', N'Hồ Chí Minh', 25000000, N'Giao nhanh trong ngày', N'Đang chờ xử lý', 50000);

DECLARE @MaDH1 INT = SCOPE_IDENTITY();
INSERT INTO tblChiTietDH (MaDH, IDSP, GiaBan, SoLuong)
VALUES 
(@MaDH1, 1, 15000000, 1),
(@MaDH1, 2, 10000000, 1);
GO

-- Đơn hàng 2: Người dùng IDND = 3 (Lê Văn C)
INSERT INTO tblDonHang (IDND, TenNguoiNhan, SDTNguoiNhan, EmailNguoiNhan, DiaChiGiaoHang, TongTien, GhiChu, TrangThaiDH, PhiVanChuyen)
VALUES (3, N'Lê Văn C', '0912345678', 'levanc@gmail.com', N'Đà Nẵng', 32000000, N'Liên hệ trước khi giao', N'Đang chờ xử lý', 70000);

DECLARE @MaDH2 INT = SCOPE_IDENTITY();
INSERT INTO tblChiTietDH (MaDH, IDSP, GiaBan, SoLuong)
VALUES 
(@MaDH2, 3, 16000000, 1),
(@MaDH2, 4, 16000000, 1);
GO

-- Đơn hàng 3: Người dùng IDND = 4 (Phạm Thị D)
INSERT INTO tblDonHang (IDND, TenNguoiNhan, SDTNguoiNhan, EmailNguoiNhan, DiaChiGiaoHang, TongTien, GhiChu, TrangThaiDH, PhiVanChuyen)
VALUES (4, N'Phạm Thị D', '0923456789', 'phamthid@gmail.com', N'Cần Thơ', 18000000, N'Giao giờ hành chính', N'Đang chờ xử lý', 60000);

DECLARE @MaDH3 INT = SCOPE_IDENTITY();
INSERT INTO tblChiTietDH (MaDH, IDSP, GiaBan, SoLuong)
VALUES 
(@MaDH3, 5, 18000000, 1);
GO

-- Đơn hàng 4: Người dùng IDND = 5 (Hoàng Văn E)
INSERT INTO tblDonHang (IDND, TenNguoiNhan, SDTNguoiNhan, EmailNguoiNhan, DiaChiGiaoHang, TongTien, GhiChu, TrangThaiDH, PhiVanChuyen)
VALUES (5, N'Hoàng Văn E', '0934567890', 'hoangvane@gmail.com', N'Hải Phòng', 36000000, N'Giao tận nơi, gọi trước', N'Đang chờ xử lý', 80000);

DECLARE @MaDH4 INT = SCOPE_IDENTITY();
INSERT INTO tblChiTietDH (MaDH, IDSP, GiaBan, SoLuong)
VALUES 
(@MaDH4, 6, 18000000, 2);
GO

-- Đơn hàng 5: Người dùng IDND = 6 (Đỗ Thị F)
INSERT INTO tblDonHang (IDND, TenNguoiNhan, SDTNguoiNhan, EmailNguoiNhan, DiaChiGiaoHang, TongTien, GhiChu, TrangThaiDH, PhiVanChuyen)
VALUES (6, N'Đỗ Thị F', '0945678901', 'dothif@gmail.com', N'Bình Dương', 20000000, N'Giao buổi tối', N'Đang chờ xử lý', 50000);

DECLARE @MaDH5 INT = SCOPE_IDENTITY();
INSERT INTO tblChiTietDH (MaDH, IDSP, GiaBan, SoLuong)
VALUES 
(@MaDH5, 7, 20000000, 1);
GO
--=============================================== End insert Đơn hàng ===============================================

--=============================================== Start insert Thanh toán ===============================================
-- Thanh toán cho Đơn hàng 1
INSERT INTO tblThanhToan (MaDH, PhuongThucTT, ThanhTien, TrangThaiTT)
VALUES (1, N'Tiền mặt', 25000000 + 50000, N'Đã thanh toán');
go
-- Thanh toán cho Đơn hàng 2
INSERT INTO tblThanhToan (MaDH, PhuongThucTT, ThanhTien, TrangThaiTT)
VALUES (2, N'Thẻ ngân hàng', 32000000 + 70000, N'Đã thanh toán');
go
-- Thanh toán cho Đơn hàng 3
INSERT INTO tblThanhToan (MaDH, PhuongThucTT, ThanhTien, TrangThaiTT)
VALUES (3, N'Tiền mặt', 18000000 + 60000, N'Chưa thanh toán');
go
-- Thanh toán cho Đơn hàng 4
INSERT INTO tblThanhToan (MaDH, PhuongThucTT, ThanhTien, TrangThaiTT)
VALUES (4, N'Thẻ ngân hàng', 36000000 + 80000, N'Đã thanh toán');
go
-- Thanh toán cho Đơn hàng 5
INSERT INTO tblThanhToan (MaDH, PhuongThucTT, ThanhTien, TrangThaiTT)
VALUES (5, N'Tiền mặt', 20000000 + 50000, N'Chưa thanh toán');
go
--=============================================== End insert Thanh toán ===============================================


-- Đánh giá sản phẩm
INSERT INTO tblDanhGia (IDSP, IDND, TenNguoiDG, SoSao, BinhLuan)
VALUES
(1, 2, N'Trần Thị B', 5, N'Sản phẩm rất tốt, chạy mượt mà'),
(2, 3, N'Lê Văn C', 4, N'Giá hợp lý, chất lượng ổn'),
(3, 4, N'Phạm Thị D', 3, N'Dùng tạm ổn, pin hơi yếu'),
(4, 5, N'Hoàng Văn E', 5, N'Màn hình sắc nét, rất hài lòng'),
(5, 6, N'Đỗ Thị F', 4, N'Giao hàng nhanh, sản phẩm đúng mô tả');
go

-- Liên hệ khách hàng
INSERT INTO tblLienHe (IDND, GioTinhNgLH, EmailNgLH, SDTNgLH, VanBanLH)
VALUES
(2, N'Nữ', 'user1@gmail.com', '0912345678', N'Tôi muốn hỏi về chính sách bảo hành'),
(3, N'Nam', 'user2@gmail.com', '0923456789', N'Laptop bị lỗi màn hình, cần hỗ trợ'),
(NULL, N'Nữ', 'khachvanglai@gmail.com', '0900000000', N'Tôi muốn tư vấn mua laptop gaming'),
(4, N'Nữ', 'user3@gmail.com', '0934567890', N'Xin báo giá chi tiết sản phẩm mới'),
(5, N'Nam', 'user4@gmail.com', '0945678901', N'Tôi muốn đổi địa chỉ giao hàng cho đơn hàng vừa đặt');

