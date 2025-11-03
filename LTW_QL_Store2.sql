create database LTW_QL_Store2

create table SanPham
(
	MaSP int identity not null primary key,
	TenSP nvarchar(30),
	DonGia float,
	HinhAnh nvarchar(30),
	MoTa nvarchar(100),
	SoLuongTon int
)
create table KhachHang
(
	MaKH int identity not null primary key,
	TenKH nvarchar(30),
	DiaChi nvarchar(30),
	SDT nvarchar(11)
)

create table HoaDon
(
	MaHD int identity not null primary key,
	NgayHoaDon date,
	MaKH int ,
	constraint FK_KH foreign key (MaKH) references KhachHang(MaKH)
)

create table ChiTiet
(
	MaHD int,
	MaSP int,
	SoLuong int,
	constraint PK_CT primary key(MaHD,MaSP),
	constraint FK_HD foreign key(MaHD) references HoaDon(MaHD),
	constraint FK_SP foreign key(MaSP) references SanPham(MaSP)
)

Alter table KhachHang
Add MatKhau nvarchar(30)

-- Bảng Sách (SanPham)
insert into SanPham (TenSP, DonGia, HinhAnh, MoTa, SoLuongTon) values
(N'Tiếng Gọi Của Hoang Dã', 95000, N'tienggoicuahoangda.jpg', N'Tác phẩm kinh điển của Jack London về bản năng sinh tồn và tự do.', 25),
(N'Ông Già Và Biển Cả', 87000, N'onggiavabienca.jpg', N'Truyện ngắn bất hủ của Ernest Hemingway về nghị lực và cô độc.', 20),
(N'Chuông Nguyện Hồn Ai', 129000, N'chuongnguyenhonai.jpg', N'Tiểu thuyết triết lý và chiến tranh của Ernest Hemingway.', 18),
(N'Đồi Gió Hú', 119000, N'doigiohu.jpg', N'Tác phẩm lãng mạn và u tối của Emily Brontë.', 22),
(N'Kiêu Hãnh Và Định Kiến', 115000, N'kieuhanhvadinhkien.jpg', N'Tác phẩm kinh điển của Jane Austen, biểu tượng văn học Anh thế kỷ 19.', 28),
(N'Tội Ác Và Hình Phạt', 155000, N'toiacvahinhphat.jpg', N'Tiểu thuyết tâm lý triết học của Fyodor Dostoevsky.', 15),
(N'Chiến Tranh Và Hòa Bình', 189000, N'chientranhhoabinh.jpg', N'Tác phẩm đồ sộ của Lev Tolstoy về chiến tranh, tình yêu và số phận.', 10),
(N'Kafka Bên Bờ Biển', 135000, N'kafkabien.jpg', N'Tiểu thuyết siêu thực của Haruki Murakami, nơi thực tại và mộng tưởng giao hòa.', 20),
(N'Rừng Nauy', 125000, N'rungnauy.jpg', N'Tác phẩm nổi tiếng nhất của Haruki Murakami, kể về cô đơn và tuổi trẻ.', 24),
(N'Hoàng Tử Bé', 98000, N'hoangtube.jpg', N'Truyện ngụ ngôn triết học của Antoine de Saint-Exupéry, dành cho người từng là trẻ con.', 30),
(N'Bắt Trẻ Đồng Xanh', 110000, N'battredongxanh.jpg', N'Tác phẩm nổi tiếng của J.D. Salinger, biểu tượng của tuổi nổi loạn.', 19),
(N'Muôn Kiếp Nhân Sinh', 145000, N'muonkiepnhansinh.jpg', N'Tác phẩm triết học về luân hồi, tái sinh và nhân quả.', 16),
(N'Muôn Năm Cô Đơn', 139000, N'muonnamcodon.jpg', N'Tiểu thuyết kỳ ảo và hiện thực huyền ảo của Gabriel García Márquez.', 18),
(N'Người Xa Lạ', 115000, N'nguoi_xa_la.jpg', N'Tác phẩm triết học của Albert Camus về sự phi lý của cuộc sống.', 21),
(N'Lược Sử Thời Gian', 165000, N'luocsuthoigian.jpg', N'Tác phẩm khoa học kinh điển của Stephen Hawking, nửa tiểu thuyết nửa triết học.', 12),
(N'Tên Của Đóa Hồng', 132000, N'tencuadoahong.jpg', N'Tiểu thuyết trinh thám lịch sử của Umberto Eco.', 14),
(N'Người Đọc', 128000, N'nguoi_doc.jpg', N'Tiểu thuyết Đức của Bernhard Schlink, đầy ám ảnh và xúc động.', 17),
(N'Mật Mã Da Vinci', 145000, N'matma_davinci.jpg', N'Tiểu thuyết trinh thám hiện đại của Dan Brown.', 20),
(N'To Kill a Mockingbird', 125000, N'tokillamockingbird.jpg', N'Tác phẩm của Harper Lee về công lý và định kiến chủng tộc.', 26),
(N'1984', 139000, N'1984.jpg', N'Tác phẩm dystopia kinh điển của George Orwell.', 22);

-- Bảng Khách hàng
insert into KhachHang (TenKH, DiaChi, SDT) values
(N'Nguyễn Minh Khang', N'Hà Nội', '0901123456'),
(N'Lê Thị Mai', N'Hồ Chí Minh', '0902234567'),
(N'Trần Quốc Huy', N'Đà Nẵng', '0903345678'),
(N'Phạm Thị Lan', N'Huế', '0904456789'),
(N'Hoàng Đức Anh', N'Hải Phòng', '0905567890'),
(N'Nguyễn Thị Hương', N'Vũng Tàu', '0906678901'),
(N'Lâm Tuấn Kiệt', N'Cần Thơ', '0907789012'),
(N'Đỗ Hoài Nam', N'Nha Trang', '0908890123'),
(N'Bùi Minh Phúc', N'Hà Nội', '0909901234'),
(N'Vũ Thu Hằng', N'Bình Dương', '0910012345');

-- Bảng Hóa đơn
insert into HoaDon (NgayHoaDon, MaKH) values
('2025-09-20', 1),
('2025-09-22', 2),
('2025-09-24', 3),
('2025-09-25', 4),
('2025-09-27', 5),
('2025-09-28', 6),
('2025-09-29', 7),
('2025-09-30', 8),
('2025-10-01', 9),
('2025-10-02', 10);

-- Bảng Chi tiết hóa đơn
insert into ChiTiet (MaHD, MaSP, SoLuong) values
(1, 1, 2),
(1, 2, 1),
(2, 3, 1),
(2, 4, 1),
(3, 5, 1),
(3, 6, 1),
(4, 7, 2),
(4, 8, 1),
(5, 9, 1),
(5, 10, 2),
(6, 11, 1),
(6, 12, 1),
(7, 13, 2),
(7, 14, 1),
(8, 15, 1),
(8, 16, 1),
(9, 17, 2),
(9, 18, 1),
(10, 19, 1),
(10, 20, 1);