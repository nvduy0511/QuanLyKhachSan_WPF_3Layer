# Hướng dẫn triển khai: Quản lý khách sạn (WPF, 3 lớp)

Tài liệu hướng dẫn chạy project trên máy Windows mới bằng Visual Studio và Microsoft SQL Server.

> **Cần biết trước:** repo không kèm file database (`.sql`, `.bak`, `.mdf`). Script ở [Bước 3](#bước-3-tạo-database) được dựng lại từ model `DAL/ModelQuanLyKhachSanDB.edmx`; dữ liệu mẫu là dữ liệu mới, không phải dữ liệu gốc của nhóm phát triển. Nếu bạn có file `.bak` hoặc script gốc, hãy dùng file đó và bỏ qua Bước 3.

## Tóm tắt

1. Cài Visual Studio (workload **.NET desktop development**), SQL Server Express và SSMS.
2. Mở `QuanLyKhachSan/QuanLyKhachSan.sln`.
3. Chạy các script SQL 3.1, 3.2 và 3.3 ở Bước 3 trong SSMS.
4. Sửa `data source` trong `QuanLyKhachSan/App.config` thành tên SQL Server của bạn.
5. Đặt **GUI** làm Startup Project, nhấn `F5`, đăng nhập `admin` / `admin123`.

## 1. Tổng quan project

| Project | Vai trò | Đường dẫn |
|---|---|---|
| **GUI** | Giao diện WPF, project khởi động | `QuanLyKhachSan/GUI.csproj` |
| **BUS** | Xử lý nghiệp vụ | `QuanLyKhachSan/BUS/BUS.csproj` |
| **DAL** | Truy cập dữ liệu bằng Entity Framework (Database First) | `QuanLyKhachSan/DAL/DAL.csproj` |

Thư mục `DTO/` có file project nhưng không nằm trong solution, không cần build. Các lớp DTO đang dùng nằm trong `DAL/DTO/`.

Các thư viện NuGet khai báo trong `packages.config` của GUI và DAL, không commit lên Git. Cần có Internet ở lần build đầu tiên để Visual Studio tải về `QuanLyKhachSan/packages/`.

## 2. Yêu cầu phần mềm

| Phần mềm | Phiên bản | Ghi chú |
|---|---|---|
| Windows | 10 hoặc 11 | WPF trên .NET Framework không chạy trên macOS/Linux |
| Visual Studio | 2019, 2022 hoặc 2026 (bản Community là đủ) | Solution được tạo bằng VS 2019, các bản mới hơn mở trực tiếp được |
| .NET Framework | 4.7.2 Targeting Pack | Chọn trong Visual Studio Installer |
| SQL Server | 2012 trở lên, khuyến nghị 2019/2022 Express | Model dùng mức tương thích SQL Server 2012 |
| SSMS | Bản mới | Dùng để chạy script |

Trong **Visual Studio Installer**, chọn:

- Workload **.NET desktop development**.
- Tab **Individual components**: **.NET Framework 4.7.2 targeting pack**.
- Tùy chọn: **Entity Framework 6 tools**, chỉ cần khi muốn mở và sửa file `.edmx` bằng giao diện.

Với bản mới hơn VS 2019: nếu Visual Studio đề nghị đổi target framework hoặc nâng cấp lên .NET mới, hãy **từ chối** và giữ .NET Framework 4.7.2. Nếu build hoặc designer báo lỗi lạ, đóng Visual Studio, xóa thư mục `obj/` của GUI, BUS và DAL rồi Rebuild. Không xóa `bin/Debug/Res/`, nơi chứa ảnh đại diện.

## Bước 1: Lấy mã nguồn

```bash
git clone <URL-của-repo>
```

Nếu tải bằng file ZIP: chuột phải vào file ZIP → **Properties** → tích **Unblock** → **OK**, rồi mới giải nén. Nếu bỏ qua, Windows có thể chặn file `.resx` và `.dll` khi build.

## Bước 2: Xác định tên SQL Server

Mở SSMS và thử kết nối bằng **Windows Authentication**. Tên server thường là:

| Loại cài đặt | Server name |
|---|---|
| SQL Server Express | `.\SQLEXPRESS` |
| Developer/Standard (default instance) | `.` |
| LocalDB | `(localdb)\MSSQLLocalDB` |

Nếu SSMS báo lỗi chứng chỉ, tích **Trust server certificate** rồi kết nối lại. Ghi lại tên server kết nối được để dùng ở Bước 4.

## Bước 3: Tạo database

Trong SSMS, chọn **New Query**, dán và chạy (`F5`) lần lượt ba script 3.1, 3.2, 3.3. Mỗi script chỉ chạy **một lần**; script 3.1 cần database chưa có bảng.

### 3.1. Tạo database và bảng

```sql
IF DB_ID(N'QLKhachSan') IS NULL
    CREATE DATABASE QLKhachSan;
GO

USE QLKhachSan;
GO

CREATE TABLE dbo.LoaiPhong (
    MaLoaiPhong   int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LoaiPhong PRIMARY KEY,
    TenLoaiPhong  nvarchar(50)  NOT NULL,
    SoNguoiToiDa  int           NOT NULL,
    GiaNgay       decimal(18,0) NOT NULL,
    GiaGio        decimal(18,0) NOT NULL
);

CREATE TABLE dbo.Phong (
    SoPhong       varchar(10)   NOT NULL CONSTRAINT PK_Phong PRIMARY KEY,
    TinhTrang     nvarchar(20)  NULL,
    MaLoaiPhong   int           NULL,
    CONSTRAINT FK_Phong_LoaiPhong FOREIGN KEY (MaLoaiPhong) REFERENCES dbo.LoaiPhong (MaLoaiPhong)
);

CREATE TABLE dbo.TienNghi (
    MaTN          int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TienNghi PRIMARY KEY,
    TenTN         nvarchar(50)  NOT NULL
);

CREATE TABLE dbo.CT_TienNghi (
    MaCTTN        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CT_TienNghi PRIMARY KEY,
    SoPhong       varchar(10)   NULL,
    MaTN          int           NULL,
    SL            int           NOT NULL,
    CONSTRAINT FK_CT_TienNghi_Phong1 FOREIGN KEY (SoPhong) REFERENCES dbo.Phong (SoPhong),
    CONSTRAINT FK_CT_TienNghi_TienNghi1 FOREIGN KEY (MaTN) REFERENCES dbo.TienNghi (MaTN)
);

CREATE TABLE dbo.LoaiDV (
    MaLoaiDV      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LoaiDV PRIMARY KEY,
    TenLoaiDV     nvarchar(50)  NOT NULL
);

CREATE TABLE dbo.DichVu (
    MaDV          int IDENTITY(1,1) NOT NULL CONSTRAINT PK_DichVu PRIMARY KEY,
    TenDV         nvarchar(50)  NOT NULL,
    Gia           decimal(18,0) NOT NULL,
    MaLoaiDV      int           NULL,
    CONSTRAINT FK_DichVu_LoaiDV FOREIGN KEY (MaLoaiDV) REFERENCES dbo.LoaiDV (MaLoaiDV)
);

CREATE TABLE dbo.KhachHang (
    MaKH          int IDENTITY(1,1) NOT NULL CONSTRAINT PK_KhachHang PRIMARY KEY,
    TenKH         nvarchar(50)  NOT NULL,
    CCCD          nchar(12)     NOT NULL,
    SDT           nchar(10)     NOT NULL,
    DiaChi        nvarchar(100) NOT NULL,
    GioiTinh      nvarchar(4)   NOT NULL,
    QuocTich      nvarchar(20)  NOT NULL
);

CREATE TABLE dbo.NhanVien (
    MaNV          int IDENTITY(1,1) NOT NULL CONSTRAINT PK_NhanVien PRIMARY KEY,
    HoTen         nvarchar(50)  NOT NULL,
    NTNS          date          NOT NULL,
    CCCD          varchar(12)   NOT NULL,
    SDT           varchar(12)   NOT NULL,
    DiaChi        nvarchar(70)  NOT NULL,
    GioiTinh      nvarchar(4)   NOT NULL,
    Luong         decimal(18,0) NOT NULL,
    ChucVu        nvarchar(30)  NOT NULL
);

CREATE TABLE dbo.TaiKhoan (
    username      varchar(20)   NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    [password]    varchar(50)   NOT NULL,
    CapDoQuyen    int           NOT NULL,
    MaNV          int           NOT NULL,
    avatar        varchar(50)   NULL,
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien (MaNV)
);

CREATE TABLE dbo.PhieuThue (
    MaPhieuThue   int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PhieuThue PRIMARY KEY,
    NgayLapPhieu  datetime      NOT NULL,
    MaKH          int           NULL,
    MaNV          int           NULL,
    CONSTRAINT FK_PhieuThue_KhachHang FOREIGN KEY (MaKH) REFERENCES dbo.KhachHang (MaKH),
    CONSTRAINT FK_PhieuThue_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien (MaNV)
);

CREATE TABLE dbo.CT_PhieuThue (
    MaCTPT        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CT_PhieuThue PRIMARY KEY,
    SoPhong       varchar(10)   NULL,
    MaPhieuThue   int           NULL,
    NgayBD        datetime      NULL,
    NgayKT        datetime      NULL,
    TinhTrangThue nvarchar(30)  NULL,
    SoNguoiO      int           NULL,
    TienPhong     decimal(18,3) NULL,
    NgayTraThucTe datetime      NULL,
    CONSTRAINT FK_CT_PhieuThue_PhieuThue FOREIGN KEY (MaPhieuThue) REFERENCES dbo.PhieuThue (MaPhieuThue) ON DELETE CASCADE,
    CONSTRAINT FK_CT_PhieuThue_Phong FOREIGN KEY (SoPhong) REFERENCES dbo.Phong (SoPhong)
);

CREATE TABLE dbo.CT_SDDichVu (
    MaCTSDDV      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CT_SDDichVu PRIMARY KEY,
    MaCTPT        int           NULL,
    MaDV          int           NULL,
    SL            int           NOT NULL,
    ThanhTien     decimal(18,0) NOT NULL,
    CONSTRAINT FK_CT_SDDichVu_CT_PhieuThue FOREIGN KEY (MaCTPT) REFERENCES dbo.CT_PhieuThue (MaCTPT),
    CONSTRAINT FK_CT_SDDichVu_DichVu1 FOREIGN KEY (MaDV) REFERENCES dbo.DichVu (MaDV)
);

CREATE TABLE dbo.HoaDon (
    MaHD          int IDENTITY(1,1) NOT NULL CONSTRAINT PK_HoaDon PRIMARY KEY,
    NgayLap       datetime      NOT NULL,
    MaNV          int           NULL,
    TongTien      decimal(18,0) NOT NULL,
    MaCTPT        int           NULL,
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien (MaNV),
    CONSTRAINT FK_HoaDon_CT_PhieuThue FOREIGN KEY (MaCTPT) REFERENCES dbo.CT_PhieuThue (MaCTPT)
);
GO
```

Model còn khai báo bảng `sysdiagrams` (sơ đồ của SSMS). Ứng dụng không truy vấn bảng này nên không cần tạo.

### 3.2. Thêm dữ liệu mẫu

Ứng dụng không có màn hình tạo tài khoản, loại phòng, phòng hay dịch vụ, nên các dữ liệu này phải được thêm bằng SQL.

```sql
USE QLKhachSan;
GO

INSERT INTO dbo.LoaiPhong (TenLoaiPhong, SoNguoiToiDa, GiaNgay, GiaGio) VALUES
(N'Phòng đơn',      2, 300000,  50000),
(N'Phòng đôi',      4, 500000,  80000),
(N'Phòng gia đình', 6, 900000, 150000);

INSERT INTO dbo.Phong (SoPhong, TinhTrang, MaLoaiPhong) VALUES
('P101', N'Đã dọn dẹp',   (SELECT MaLoaiPhong FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Phòng đơn')),
('P102', N'Đã dọn dẹp',   (SELECT MaLoaiPhong FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Phòng đơn')),
('P201', N'Đã dọn dẹp',   (SELECT MaLoaiPhong FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Phòng đôi')),
('P202', N'Chưa dọn dẹp', (SELECT MaLoaiPhong FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Phòng đôi')),
('P301', N'Đã dọn dẹp',   (SELECT MaLoaiPhong FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Phòng gia đình'));

INSERT INTO dbo.LoaiDV (TenLoaiDV) VALUES
(N'Đồ uống'),
(N'Thức ăn'),
(N'Giặt ủi');

INSERT INTO dbo.DichVu (TenDV, Gia, MaLoaiDV) VALUES
(N'Nước suối',     10000, (SELECT MaLoaiDV FROM dbo.LoaiDV WHERE TenLoaiDV = N'Đồ uống')),
(N'Cà phê',        25000, (SELECT MaLoaiDV FROM dbo.LoaiDV WHERE TenLoaiDV = N'Đồ uống')),
(N'Mì xào bò',     50000, (SELECT MaLoaiDV FROM dbo.LoaiDV WHERE TenLoaiDV = N'Thức ăn')),
(N'Giặt ủi (bộ)',  40000, (SELECT MaLoaiDV FROM dbo.LoaiDV WHERE TenLoaiDV = N'Giặt ủi'));

INSERT INTO dbo.NhanVien (HoTen, NTNS, CCCD, SDT, DiaChi, GioiTinh, Luong, ChucVu) VALUES
(N'Quản trị viên', '19900101', '000000000001', '0900000001', N'Hà Nội', N'Nam', 15000000, N'Quản lý'),
(N'Lễ tân mẫu',    '19950101', '000000000002', '0900000002', N'Hà Nội', N'Nữ',   8000000, N'Lễ tân');

INSERT INTO dbo.TaiKhoan (username, [password], CapDoQuyen, MaNV, avatar) VALUES
('admin',  LOWER(CONVERT(varchar(32), HASHBYTES('MD5', 'admin123'),  2)), 1,
    (SELECT MaNV FROM dbo.NhanVien WHERE CCCD = '000000000001'), NULL),
('letan',  LOWER(CONVERT(varchar(32), HASHBYTES('MD5', 'letan123'),  2)), 2,
    (SELECT MaNV FROM dbo.NhanVien WHERE CCCD = '000000000002'), NULL);
GO
```

| Tài khoản | Mật khẩu | `CapDoQuyen` | Menu |
|---|---|---|---|
| `admin` | `admin123` | 1 | Đầy đủ 9 mục |
| `letan` | `letan123` | 2 | 4 mục đầu |

Lưu ý khi tự thêm dữ liệu:

- **Mật khẩu** được lưu dạng MD5. Không viết `N'...'` trong `HASHBYTES`, vì chuỗi Unicode cho ra mã băm khác và sẽ không đăng nhập được.
- **Tên loại phòng** phải đúng `Phòng đơn`, `Phòng đôi` hoặc `Phòng gia đình`. Phòng thuộc loại khác không hiện trên màn hình Phòng.
- **`Phong.TinhTrang`** là tình trạng dọn dẹp, nhận `Đã dọn dẹp`, `Chưa dọn dẹp` hoặc `Sửa chữa`. Không để `NULL`.
- Luôn thêm tiền tố `N` trước chuỗi tiếng Việt để không mất dấu.
- Hai tài khoản trên chỉ để chạy thử. Hãy đổi mật khẩu trước khi dùng thật.

### 3.3. Thêm dữ liệu giả lập cho các bảng còn lại

Script này điền các bảng mà mục 3.2 chưa có dữ liệu. Chạy **sau** script 3.2.

| Bảng | Số dòng |
|---|---|
| `TienNghi` | 12 |
| `CT_TienNghi` | 50 |
| `KhachHang` | 30 |
| `PhieuThue` | 63 |
| `CT_PhieuThue` | 68 (58 đã thanh toán, 2 đang thuê, 8 đã đặt) |
| `CT_SDDichVu` | 124 |
| `HoaDon` | 58 |

- Ngày thuê được tính theo **ngày bạn chạy script**: từ khoảng 90 ngày trước đến 9 ngày sau. Trên màn hình **Phòng**, hãy đổi ngày sang hôm nay để thấy phòng đang thuê, vì màn hình này mặc định ở 02/10/2021.
- Tên, CCCD và số điện thoại đều là giả lập. CCCD bắt đầu bằng `9000000000`.
- Nếu có lỗi, toàn bộ thay đổi được hoàn tác. Chạy lần thứ hai sẽ báo lỗi và không thêm gì.
- Nếu bạn đã tự đặt phòng trong ứng dụng, các phiếu giả lập trùng lịch sẽ được bỏ qua, nên số dòng có thể ít hơn bảng trên.

```sql
USE QLKhachSan;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Mốc thời gian: mọi ngày thuê được tính lệch so với ngày này
DECLARE @HomNay datetime = CAST(GETDATE() AS date);

BEGIN TRY
BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM dbo.KhachHang WHERE CCCD = N'900000000001')
    BEGIN THROW 50001, N'Dữ liệu giả lập đã được thêm trước đó.', 1; END;
IF (SELECT COUNT(*) FROM dbo.Phong WHERE SoPhong IN ('P101', 'P102', 'P201', 'P202', 'P301')) < 5
   OR (SELECT COUNT(*) FROM dbo.TaiKhoan WHERE username IN ('admin', 'letan')) < 2
   OR (SELECT COUNT(*) FROM dbo.DichVu WHERE TenDV IN (N'Nước suối', N'Cà phê', N'Mì xào bò', N'Giặt ủi (bộ)')) <> 4
    BEGIN THROW 50002, N'Thiếu hoặc trùng dữ liệu mẫu của mục 3.2.', 1; END;

-- 1. Tiện nghi
INSERT INTO dbo.TienNghi (TenTN) VALUES
    (N'Tivi'), (N'Điều hòa'), (N'Tủ lạnh mini'), (N'Máy nước nóng'), (N'Máy sấy tóc'), (N'Ấm đun nước'),
    (N'Giường đơn'), (N'Giường đôi'), (N'Tủ quần áo'), (N'Bàn làm việc'), (N'Két sắt'), (N'Ghế sofa');

-- 2. Tiện nghi của từng phòng, theo loại phòng
CREATE TABLE #TN (
    TenTN         nvarchar(50) COLLATE DATABASE_DEFAULT NOT NULL,
    TenLoaiPhong  nvarchar(50) COLLATE DATABASE_DEFAULT NOT NULL,
    SL            int NOT NULL
);

INSERT INTO #TN (TenTN, TenLoaiPhong, SL) VALUES
    (N'Tivi',          N'Phòng đơn', 1), (N'Tivi',          N'Phòng đôi', 1), (N'Tivi',          N'Phòng gia đình', 2),
    (N'Điều hòa',      N'Phòng đơn', 1), (N'Điều hòa',      N'Phòng đôi', 1), (N'Điều hòa',      N'Phòng gia đình', 2),
    (N'Tủ lạnh mini',  N'Phòng đơn', 1), (N'Tủ lạnh mini',  N'Phòng đôi', 1), (N'Tủ lạnh mini',  N'Phòng gia đình', 1),
    (N'Máy nước nóng', N'Phòng đơn', 1), (N'Máy nước nóng', N'Phòng đôi', 1), (N'Máy nước nóng', N'Phòng gia đình', 2),
    (N'Máy sấy tóc',   N'Phòng đơn', 1), (N'Máy sấy tóc',   N'Phòng đôi', 1), (N'Máy sấy tóc',   N'Phòng gia đình', 2),
    (N'Ấm đun nước',   N'Phòng đơn', 1), (N'Ấm đun nước',   N'Phòng đôi', 1), (N'Ấm đun nước',   N'Phòng gia đình', 1),
    (N'Giường đôi',    N'Phòng đơn', 1), (N'Giường đôi',    N'Phòng đôi', 2), (N'Giường đôi',    N'Phòng gia đình', 2),
    (N'Giường đơn',    N'Phòng gia đình', 2),
    (N'Tủ quần áo',    N'Phòng đơn', 1), (N'Tủ quần áo',    N'Phòng đôi', 1), (N'Tủ quần áo',    N'Phòng gia đình', 2),
    (N'Bàn làm việc',  N'Phòng đơn', 1), (N'Bàn làm việc',  N'Phòng đôi', 1), (N'Bàn làm việc',  N'Phòng gia đình', 1),
    (N'Két sắt',       N'Phòng đôi', 1), (N'Két sắt',       N'Phòng gia đình', 1),
    (N'Ghế sofa',      N'Phòng gia đình', 1);

INSERT INTO dbo.CT_TienNghi (SoPhong, MaTN, SL)
SELECT p.SoPhong, tn.MaTN, t.SL
FROM #TN t
JOIN dbo.TienNghi tn ON tn.TenTN = t.TenTN
JOIN dbo.LoaiPhong lp ON lp.TenLoaiPhong = t.TenLoaiPhong
JOIN dbo.Phong p ON p.MaLoaiPhong = lp.MaLoaiPhong;

-- 3. Khách hàng (tên, CCCD, SĐT đều là giả lập)
INSERT INTO dbo.KhachHang (TenKH, CCCD, SDT, GioiTinh, DiaChi, QuocTich) VALUES
    (N'Nguyễn Văn Hùng',            '900000000001', '0900000101', N'Nam', N'Số 12 Trần Phú, Ba Đình, Hà Nội', N'Việt Nam'),
    (N'Trần Thị Mai',               '900000000002', '0900000102', N'Nữ', N'45 Lê Lợi, Quận 1, TP. Hồ Chí Minh', N'Việt Nam'),
    (N'Lê Hoàng Nam',               '900000000003', '0900000103', N'Nam', N'78 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', N'Việt Nam'),
    (N'Phạm Thu Hà',                '900000000004', '0900000104', N'Nữ', N'23 Lạch Tray, Ngô Quyền, Hải Phòng', N'Việt Nam'),
    (N'Hoàng Minh Tuấn',            '900000000005', '0900000105', N'Nam', N'56 Hùng Vương, TP. Huế, Thừa Thiên Huế', N'Việt Nam'),
    (N'Vũ Ngọc Lan',                '900000000006', '0900000106', N'Nữ', N'9 Trần Hưng Đạo, TP. Nam Định, Nam Định', N'Việt Nam'),
    (N'Đặng Quốc Bảo',              '900000000007', '0900000107', N'Nam', N'101 Đường 30/4, Ninh Kiều, Cần Thơ', N'Việt Nam'),
    (N'Bùi Thị Hương',              '900000000008', '0900000108', N'Nữ', N'34 Quang Trung, TP. Thái Bình, Thái Bình', N'Việt Nam'),
    (N'Đỗ Đức Anh',                 '900000000009', '0900000109', N'Nam', N'67 Cầu Giấy, Cầu Giấy, Hà Nội', N'Việt Nam'),
    (N'Hồ Thị Thanh Trúc',          '900000000010', '0900000110', N'Nữ', N'15 Nguyễn Huệ, TP. Quy Nhơn, Bình Định', N'Việt Nam'),
    (N'Ngô Gia Huy',                '900000000011', '0900000111', N'Nam', N'88 Lê Thánh Tông, Hạ Long, Quảng Ninh', N'Việt Nam'),
    (N'Dương Thùy Linh',            '900000000012', '0900000112', N'Nữ', N'27 Hoàng Văn Thụ, TP. Thái Nguyên, Thái Nguyên', N'Việt Nam'),
    (N'Lý Thành Đạt',               '900000000013', '0900000113', N'Nam', N'142 Cách Mạng Tháng 8, Quận 3, TP. Hồ Chí Minh', N'Việt Nam'),
    (N'Phan Thị Kim Ngân',          '900000000014', '0900000114', N'Nữ', N'61 Phan Đình Phùng, Đà Lạt, Lâm Đồng', N'Việt Nam'),
    (N'Võ Minh Khôi',               '900000000015', '0900000115', N'Nam', N'19 Trần Phú, Nha Trang, Khánh Hòa', N'Việt Nam'),
    (N'Trịnh Thị Bích Ngọc',        '900000000016', '0900000116', N'Nữ', N'72 Lê Hoàn, TP. Thanh Hóa, Thanh Hóa', N'Việt Nam'),
    (N'Đinh Công Mạnh',             '900000000017', '0900000117', N'Nam', N'5 Đinh Tiên Hoàng, TP. Ninh Bình, Ninh Bình', N'Việt Nam'),
    (N'Mai Phương Thảo',            '900000000018', '0900000118', N'Nữ', N'38 Quang Trung, TP. Vinh, Nghệ An', N'Việt Nam'),
    (N'Cao Xuân Trường',            '900000000019', '0900000119', N'Nam', N'83 Trần Phú, TP. Hà Tĩnh, Hà Tĩnh', N'Việt Nam'),
    (N'Tạ Thị Hồng Nhung',          '900000000020', '0900000120', N'Nữ', N'16 Ngô Gia Tự, TP. Bắc Ninh, Bắc Ninh', N'Việt Nam'),
    (N'Lương Văn Phúc',             '900000000021', '0900000121', N'Nam', N'49 Lý Thường Kiệt, TP. Lạng Sơn, Lạng Sơn', N'Việt Nam'),
    (N'Huỳnh Ngọc Trâm',            '900000000022', '0900000122', N'Nữ', N'92 Hùng Vương, TP. Mỹ Tho, Tiền Giang', N'Việt Nam'),
    (N'Nguyễn Hữu Thắng',           '900000000023', '0900000123', N'Nam', N'210 Phạm Văn Thuận, Biên Hòa, Đồng Nai', N'Việt Nam'),
    (N'Trần Khánh Vy',              '900000000024', '0900000124', N'Nữ', N'33 Đại lộ Bình Dương, Thủ Dầu Một, Bình Dương', N'Việt Nam'),
    (N'Lê Quang Vinh',              '900000000025', '0900000125', N'Nam', N'7 Nguyễn Tất Thành, Buôn Ma Thuột, Đắk Lắk', N'Việt Nam'),
    (N'Phạm Thị Diễm My',           '900000000026', '0900000126', N'Nữ', N'58 Trần Hưng Đạo, Long Xuyên, An Giang', N'Việt Nam'),
    (N'Hoàng Trọng Nghĩa',          '900000000027', '0900000127', N'Nam', N'26 Lê Duẩn, TP. Đông Hà, Quảng Trị', N'Việt Nam'),
    (N'Vũ Hải Yến',                 '900000000028', '0900000128', N'Nữ', N'114 Nguyễn Lương Bằng, TP. Hải Dương, Hải Dương', N'Việt Nam'),
    (N'Đoàn Văn Lâm',               '900000000029', '0900000129', N'Nam', N'41 Ba Cu, TP. Vũng Tàu, Bà Rịa - Vũng Tàu', N'Việt Nam'),
    (N'Nguyễn Thị Quỳnh Anh',       '900000000030', '0900000130', N'Nữ', N'65 Láng Hạ, Đống Đa, Hà Nội', N'Việt Nam');

-- 4. Danh sách thuê phòng. Mỗi dòng là một phòng; các dòng cùng Phieu thuộc cùng một phiếu thuê.
--    NgayLech: số ngày so với hôm nay (âm = quá khứ). DatTruoc: đặt trước bao nhiêu ngày.
CREATE TABLE #Thue (
    Dong          int NOT NULL PRIMARY KEY,
    Phieu         int NOT NULL,
    CCCD          nchar(12)    COLLATE DATABASE_DEFAULT NOT NULL,
    SoPhong       varchar(10)  COLLATE DATABASE_DEFAULT NOT NULL,
    NgayLech      int NOT NULL,
    GioBD         int NOT NULL,
    SoGio         int NOT NULL,
    SoNguoiO      int NOT NULL,
    DatTruoc      int NOT NULL,
    TaiKhoan      varchar(20)  COLLATE DATABASE_DEFAULT NOT NULL,
    TinhTrangThue nvarchar(30) COLLATE DATABASE_DEFAULT NOT NULL,
    NgayBD        datetime NULL,
    NgayKT        datetime NULL,
    NgayLapPhieu  datetime NULL,
    MaPhieuThue   int NULL,
    MaCTPT        int NULL
);

INSERT INTO #Thue (Dong, Phieu, CCCD, SoPhong, NgayLech, GioBD, SoGio, SoNguoiO, DatTruoc, TaiKhoan, TinhTrangThue) VALUES
    ( 1,  1, '900000000030', 'P301', -90, 14, 94, 1,  7, 'letan', N'Đã thanh toán'),
    ( 2,  2, '900000000025', 'P102', -89, 14, 94, 2,  7, 'letan', N'Đã thanh toán'),
    ( 3,  3, '900000000018', 'P201', -89, 14, 94, 3,  7, 'admin', N'Đã thanh toán'),
    ( 4,  4, '900000000020', 'P202', -89, 14, 46, 1,  7, 'letan', N'Đã thanh toán'),
    ( 5,  5, '900000000029', 'P101', -88, 14, 46, 2,  2, 'letan', N'Đã thanh toán'),
    ( 6,  6, '900000000014', 'P301', -82, 14, 46, 5,  3, 'letan', N'Đã thanh toán'),
    ( 7,  7, '900000000008', 'P102', -81, 14, 94, 1,  4, 'letan', N'Đã thanh toán'),
    ( 8,  8, '900000000016', 'P202', -80, 14, 94, 1,  7, 'letan', N'Đã thanh toán'),
    ( 9,  9, '900000000013', 'P101', -77, 14, 94, 1,  7, 'admin', N'Đã thanh toán'),
    (10, 10, '900000000012', 'P201', -75, 14, 70, 4,  6, 'letan', N'Đã thanh toán'),
    (11, 10, '900000000012', 'P202', -75, 14, 70, 3,  6, 'letan', N'Đã thanh toán'),
    (12, 11, '900000000015', 'P301', -75, 15,  5, 1,  0, 'letan', N'Đã thanh toán'),
    (13, 12, '900000000007', 'P201', -71, 14, 94, 2,  3, 'letan', N'Đã thanh toán'),
    (14, 13, '900000000001', 'P202', -71, 14, 46, 4,  4, 'letan', N'Đã thanh toán'),
    (15, 14, '900000000002', 'P102', -70, 14, 94, 1,  5, 'letan', N'Đã thanh toán'),
    (16, 15, '900000000005', 'P301', -67, 14, 70, 1,  5, 'letan', N'Đã thanh toán'),
    (17, 16, '900000000022', 'P202', -66, 14, 94, 4,  1, 'letan', N'Đã thanh toán'),
    (18, 17, '900000000028', 'P102', -63, 14, 46, 1,  7, 'letan', N'Đã thanh toán'),
    (19, 18, '900000000023', 'P201', -63, 15,  3, 4,  0, 'letan', N'Đã thanh toán'),
    (20, 19, '900000000010', 'P101', -63, 18,  2, 1,  0, 'letan', N'Đã thanh toán'),
    (21, 20, '900000000003', 'P202', -59, 14, 70, 3,  7, 'letan', N'Đã thanh toán'),
    (22, 21, '900000000019', 'P101', -58,  8,  5, 1,  0, 'letan', N'Đã thanh toán'),
    (23, 22, '900000000009', 'P102', -58, 14, 46, 1,  6, 'letan', N'Đã thanh toán'),
    (24, 23, '900000000011', 'P101', -54, 14, 94, 1,  6, 'letan', N'Đã thanh toán'),
    (25, 24, '900000000017', 'P301', -54, 14, 70, 5,  7, 'letan', N'Đã thanh toán'),
    (26, 25, '900000000004', 'P202', -53, 15,  4, 1,  0, 'letan', N'Đã thanh toán'),
    (27, 26, '900000000027', 'P201', -52, 14, 46, 3,  1, 'admin', N'Đã thanh toán'),
    (28, 27, '900000000021', 'P101', -48, 14, 46, 1, 10, 'letan', N'Đã thanh toán'),
    (29, 27, '900000000021', 'P102', -48, 14, 46, 1, 10, 'letan', N'Đã thanh toán'),
    (30, 28, '900000000006', 'P301', -47, 14, 46, 4,  1, 'letan', N'Đã thanh toán'),
    (31, 29, '900000000026', 'P102', -45, 14, 94, 1,  6, 'letan', N'Đã thanh toán'),
    (32, 30, '900000000024', 'P202', -45, 14, 46, 1,  4, 'letan', N'Đã thanh toán'),
    (33, 31, '900000000014', 'P101', -42, 13,  4, 1,  0, 'admin', N'Đã thanh toán'),
    (34, 32, '900000000011', 'P301', -41, 14, 70, 4,  4, 'letan', N'Đã thanh toán'),
    (35, 33, '900000000015', 'P201', -40, 14, 46, 3,  5, 'admin', N'Đã thanh toán'),
    (36, 34, '900000000013', 'P102', -34, 14, 70, 1,  5, 'admin', N'Đã thanh toán'),
    (37, 35, '900000000018', 'P101', -33, 14, 46, 2,  6, 'letan', N'Đã thanh toán'),
    (38, 36, '900000000019', 'P202', -33, 14, 46, 2,  2, 'letan', N'Đã thanh toán'),
    (39, 37, '900000000005', 'P301', -33, 14, 70, 3,  7, 'letan', N'Đã thanh toán'),
    (40, 38, '900000000008', 'P201', -32, 18,  2, 4,  0, 'admin', N'Đã thanh toán'),
    (41, 39, '900000000026', 'P201', -27, 14, 46, 2, 13, 'letan', N'Đã thanh toán'),
    (42, 39, '900000000026', 'P202', -27, 14, 46, 2, 13, 'letan', N'Đã thanh toán'),
    (43, 39, '900000000026', 'P301', -27, 14, 46, 1, 13, 'letan', N'Đã thanh toán'),
    (44, 40, '900000000030', 'P201', -24, 14, 70, 3,  2, 'letan', N'Đã thanh toán'),
    (45, 41, '900000000023', 'P202', -24, 14, 46, 1,  5, 'letan', N'Đã thanh toán'),
    (46, 42, '900000000028', 'P301', -24, 14, 70, 3,  5, 'letan', N'Đã thanh toán'),
    (47, 43, '900000000025', 'P101', -23, 18,  4, 2,  0, 'letan', N'Đã thanh toán'),
    (48, 44, '900000000020', 'P102', -21, 14, 94, 2,  4, 'letan', N'Đã thanh toán'),
    (49, 45, '900000000027', 'P201', -18, 14, 94, 1,  6, 'letan', N'Đã thanh toán'),
    (50, 46, '900000000021', 'P101', -15, 14, 70, 1,  1, 'letan', N'Đã thanh toán'),
    (51, 47, '900000000002', 'P301', -15, 14, 70, 6,  6, 'letan', N'Đã thanh toán'),
    (52, 48, '900000000012', 'P202', -13,  9,  2, 2,  0, 'letan', N'Đã thanh toán'),
    (53, 49, '900000000010', 'P102', -11, 13,  2, 2,  0, 'letan', N'Đã thanh toán'),
    (54, 50, '900000000017', 'P201',  -9, 14, 94, 1,  5, 'letan', N'Đã thanh toán'),
    (55, 51, '900000000022', 'P202',  -9, 14, 46, 4,  4, 'letan', N'Đã thanh toán'),
    (56, 52, '900000000009', 'P301',  -7, 13,  2, 3,  0, 'letan', N'Đã thanh toán'),
    (57, 53, '900000000016', 'P102',  -7, 18,  5, 1,  0, 'admin', N'Đã thanh toán'),
    (58, 54, '900000000029', 'P202',  -4, 18,  3, 1,  0, 'admin', N'Đã thanh toán'),
    (59, 55, '900000000024', 'P201',  -2, 14, 94, 4,  5, 'letan', N'Phòng đang thuê'),
    (60, 56, '900000000006', 'P101',  -1, 14, 70, 2,  3, 'admin', N'Phòng đang thuê'),
    (61, 57, '900000000004', 'P301',   0, 14, 46, 4,  4, 'letan', N'Phòng đã đặt'),
    (62, 58, '900000000003', 'P102',   1, 14, 46, 2,  3, 'letan', N'Phòng đã đặt'),
    (63, 59, '900000000007', 'P202',   2, 14, 70, 2,  6, 'letan', N'Phòng đã đặt'),
    (64, 60, '900000000006', 'P301',   5, 14, 70, 6,  7, 'admin', N'Phòng đã đặt'),
    (65, 61, '900000000028', 'P101',   6, 14, 46, 2,  8, 'admin', N'Phòng đã đặt'),
    (66, 61, '900000000028', 'P102',   6, 14, 46, 1,  8, 'admin', N'Phòng đã đặt'),
    (67, 62, '900000000013', 'P201',   7, 14, 46, 1,  9, 'letan', N'Phòng đã đặt'),
    (68, 63, '900000000005', 'P202',   9,  8,  4, 1, 10, 'letan', N'Phòng đã đặt');

UPDATE #Thue SET NgayBD = DATEADD(hour, GioBD, DATEADD(day, NgayLech, @HomNay));
UPDATE #Thue SET NgayKT = DATEADD(hour, SoGio, NgayBD),
                 NgayLapPhieu = DATEADD(minute, -15, DATEADD(day, -DatTruoc, NgayBD));

-- Bỏ các phiếu trùng lịch với phòng bạn đã tự đặt trong ứng dụng
DELETE FROM #Thue WHERE Phieu IN (
    SELECT t.Phieu
    FROM #Thue t
    JOIN dbo.CT_PhieuThue ct ON ct.SoPhong = t.SoPhong AND ct.NgayBD <= t.NgayKT AND ct.NgayKT >= t.NgayBD
);

-- 5. Phiếu thuê
INSERT INTO dbo.PhieuThue (NgayLapPhieu, MaKH, MaNV)
SELECT DISTINCT t.NgayLapPhieu, kh.MaKH, tk.MaNV
FROM #Thue t
JOIN dbo.KhachHang kh ON kh.CCCD = t.CCCD
JOIN dbo.TaiKhoan tk ON tk.username = t.TaiKhoan
ORDER BY t.NgayLapPhieu;

UPDATE #Thue SET MaPhieuThue = (
    SELECT pt.MaPhieuThue
    FROM dbo.PhieuThue pt
    JOIN dbo.KhachHang kh ON kh.MaKH = pt.MaKH
    WHERE kh.CCCD = #Thue.CCCD AND pt.NgayLapPhieu = #Thue.NgayLapPhieu
);

-- 6. Chi tiết phiếu thuê. Tiền phòng tính đúng như ứng dụng: dưới 24 giờ theo giờ, còn lại theo ngày.
INSERT INTO dbo.CT_PhieuThue (SoPhong, MaPhieuThue, NgayBD, NgayKT, TinhTrangThue, SoNguoiO, TienPhong, NgayTraThucTe)
SELECT t.SoPhong, t.MaPhieuThue, t.NgayBD, t.NgayKT, t.TinhTrangThue, t.SoNguoiO,
       CASE WHEN t.TinhTrangThue <> N'Đã thanh toán' THEN NULL
            WHEN t.SoGio >= 24 THEN (DATEDIFF(day, t.NgayBD, t.NgayKT) + 1) * lp.GiaNgay
            ELSE t.SoGio * lp.GiaGio END,
       CASE WHEN t.TinhTrangThue = N'Đã thanh toán' THEN t.NgayKT END
FROM #Thue t
JOIN dbo.Phong p ON p.SoPhong = t.SoPhong
JOIN dbo.LoaiPhong lp ON lp.MaLoaiPhong = p.MaLoaiPhong
ORDER BY t.Dong;

UPDATE #Thue SET MaCTPT = (
    SELECT ct.MaCTPT
    FROM dbo.CT_PhieuThue ct
    WHERE ct.MaPhieuThue = #Thue.MaPhieuThue AND ct.SoPhong = #Thue.SoPhong
);

-- 7. Dịch vụ đã dùng. Dong trỏ tới dòng tương ứng trong danh sách thuê phòng ở trên.
CREATE TABLE #DV (
    Dong          int NOT NULL,
    TenDV         nvarchar(50) COLLATE DATABASE_DEFAULT NOT NULL,
    SL            int NOT NULL
);

INSERT INTO #DV (Dong, TenDV, SL) VALUES
    (1, N'Mì xào bò', 3), (1, N'Giặt ủi (bộ)', 1), (3, N'Cà phê', 3), (3, N'Mì xào bò', 4),
    (4, N'Cà phê', 1), (4, N'Mì xào bò', 2), (5, N'Mì xào bò', 1), (5, N'Giặt ủi (bộ)', 3),
    (7, N'Nước suối', 1), (7, N'Cà phê', 4), (8, N'Nước suối', 1), (8, N'Cà phê', 2),
    (9, N'Nước suối', 1), (9, N'Cà phê', 2), (9, N'Mì xào bò', 1), (9, N'Giặt ủi (bộ)', 2),
    (10, N'Nước suối', 1), (10, N'Cà phê', 3), (10, N'Mì xào bò', 4), (10, N'Giặt ủi (bộ)', 1),
    (11, N'Nước suối', 2), (11, N'Cà phê', 2), (12, N'Nước suối', 6), (13, N'Nước suối', 4),
    (13, N'Mì xào bò', 2), (14, N'Nước suối', 3), (14, N'Giặt ủi (bộ)', 2), (15, N'Nước suối', 4),
    (15, N'Giặt ủi (bộ)', 2), (16, N'Cà phê', 1), (16, N'Giặt ủi (bộ)', 2), (17, N'Nước suối', 5),
    (17, N'Cà phê', 1), (18, N'Cà phê', 1), (18, N'Giặt ủi (bộ)', 3), (19, N'Nước suối', 2),
    (20, N'Nước suối', 4), (20, N'Cà phê', 3), (21, N'Nước suối', 4), (21, N'Cà phê', 2),
    (21, N'Mì xào bò', 3), (22, N'Nước suối', 3), (22, N'Mì xào bò', 4), (23, N'Nước suối', 1),
    (23, N'Cà phê', 4), (23, N'Giặt ủi (bộ)', 3), (24, N'Nước suối', 5), (24, N'Cà phê', 1),
    (24, N'Mì xào bò', 2), (24, N'Giặt ủi (bộ)', 1), (25, N'Nước suối', 6), (25, N'Mì xào bò', 2),
    (26, N'Nước suối', 4), (26, N'Mì xào bò', 1), (27, N'Nước suối', 5), (27, N'Mì xào bò', 4),
    (28, N'Nước suối', 1), (28, N'Cà phê', 2), (28, N'Giặt ủi (bộ)', 1), (29, N'Cà phê', 4),
    (29, N'Mì xào bò', 2), (29, N'Giặt ủi (bộ)', 3), (30, N'Mì xào bò', 1), (30, N'Giặt ủi (bộ)', 3),
    (31, N'Mì xào bò', 1), (31, N'Giặt ủi (bộ)', 1), (32, N'Cà phê', 1), (32, N'Mì xào bò', 4),
    (33, N'Nước suối', 5), (34, N'Nước suối', 2), (34, N'Cà phê', 4), (34, N'Mì xào bò', 3),
    (34, N'Giặt ủi (bộ)', 2), (36, N'Nước suối', 6), (36, N'Cà phê', 4), (36, N'Giặt ủi (bộ)', 1),
    (37, N'Nước suối', 3), (37, N'Giặt ủi (bộ)', 1), (40, N'Cà phê', 3), (41, N'Nước suối', 6),
    (41, N'Giặt ủi (bộ)', 1), (42, N'Nước suối', 3), (42, N'Cà phê', 2), (43, N'Nước suối', 5),
    (43, N'Cà phê', 2), (43, N'Giặt ủi (bộ)', 3), (44, N'Cà phê', 1), (44, N'Giặt ủi (bộ)', 3),
    (45, N'Mì xào bò', 1), (45, N'Giặt ủi (bộ)', 1), (46, N'Nước suối', 2), (46, N'Cà phê', 2),
    (47, N'Mì xào bò', 4), (49, N'Cà phê', 3), (49, N'Mì xào bò', 3), (49, N'Giặt ủi (bộ)', 3),
    (50, N'Cà phê', 1), (50, N'Mì xào bò', 2), (50, N'Giặt ủi (bộ)', 3), (51, N'Nước suối', 3),
    (51, N'Cà phê', 4), (51, N'Mì xào bò', 1), (51, N'Giặt ủi (bộ)', 1), (52, N'Cà phê', 3),
    (52, N'Mì xào bò', 1), (53, N'Nước suối', 5), (53, N'Cà phê', 4), (54, N'Nước suối', 5),
    (54, N'Cà phê', 4), (54, N'Mì xào bò', 2), (55, N'Nước suối', 3), (55, N'Cà phê', 3),
    (55, N'Mì xào bò', 4), (55, N'Giặt ủi (bộ)', 3), (56, N'Cà phê', 2), (57, N'Nước suối', 4),
    (57, N'Mì xào bò', 4), (58, N'Cà phê', 3), (58, N'Mì xào bò', 1), (59, N'Nước suối', 1),
    (59, N'Cà phê', 2), (59, N'Giặt ủi (bộ)', 3), (60, N'Nước suối', 5), (60, N'Cà phê', 4);

INSERT INTO dbo.CT_SDDichVu (MaCTPT, MaDV, SL, ThanhTien)
SELECT t.MaCTPT, dv.MaDV, d.SL, d.SL * dv.Gia
FROM #DV d
JOIN #Thue t ON t.Dong = d.Dong
JOIN dbo.DichVu dv ON dv.TenDV = d.TenDV
ORDER BY t.MaCTPT, dv.MaDV;

-- 8. Hóa đơn cho các phòng đã thanh toán = tiền phòng + tiền dịch vụ
INSERT INTO dbo.HoaDon (NgayLap, MaNV, TongTien, MaCTPT)
SELECT ct.NgayTraThucTe, pt.MaNV,
       ct.TienPhong + COALESCE((SELECT SUM(sd.ThanhTien) FROM dbo.CT_SDDichVu sd WHERE sd.MaCTPT = ct.MaCTPT), 0),
       ct.MaCTPT
FROM #Thue t
JOIN dbo.CT_PhieuThue ct ON ct.MaCTPT = t.MaCTPT
JOIN dbo.PhieuThue pt ON pt.MaPhieuThue = ct.MaPhieuThue
WHERE t.TinhTrangThue = N'Đã thanh toán'
ORDER BY ct.NgayTraThucTe;

DROP TABLE #DV;
DROP TABLE #Thue;
DROP TABLE #TN;

COMMIT TRANSACTION;
PRINT N'Đã thêm dữ liệu giả lập.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
```

### 3.4. Kiểm tra

```sql
USE QLKhachSan;
SELECT username, CapDoQuyen, LEN([password]) AS DoDaiMatKhau FROM dbo.TaiKhoan;
SELECT p.SoPhong, p.TinhTrang, lp.TenLoaiPhong
FROM dbo.Phong p JOIN dbo.LoaiPhong lp ON lp.MaLoaiPhong = p.MaLoaiPhong;
SELECT TinhTrangThue, COUNT(*) AS SoLuong FROM dbo.CT_PhieuThue GROUP BY TinhTrangThue;
SELECT COUNT(*) AS SoHoaDon, SUM(TongTien) AS DoanhThu FROM dbo.HoaDon;
```

Kết quả đúng: 2 tài khoản có độ dài mật khẩu 32, 5 phòng, 58 lượt đã thanh toán, 2 đang thuê, 8 đã đặt và 58 hóa đơn.

## Bước 4: Cấu hình chuỗi kết nối

Mở file **`QuanLyKhachSan/App.config`** (thuộc project **GUI**) và tìm:

```text
data source=DESKTOP-CT0V15K\SQLEXPRESS
```

`DESKTOP-CT0V15K` là tên máy của người viết code. Thay bằng tên server ở Bước 2, ví dụ:

```xml
<add name="QLKhachSanEntities" connectionString="metadata=res://*/ModelQuanLyKhachSanDB.csdl|res://*/ModelQuanLyKhachSanDB.ssdl|res://*/ModelQuanLyKhachSanDB.msl;provider=System.Data.SqlClient;provider connection string=&quot;data source=.\SQLEXPRESS;initial catalog=QLKhachSan;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework&quot;" providerName="System.Data.EntityClient" />
```

Nếu dùng tài khoản SQL Server thay cho Windows Authentication, thay `integrated security=True` bằng:

```text
user id=<tên_đăng_nhập>;password=<mật_khẩu>
```

Lưu ý:

- Giữ nguyên `name="QLKhachSanEntities"`, phần `metadata=...` và các ký tự `&quot;`.
- Khi chạy, ứng dụng chỉ đọc cấu hình của GUI. `DAL/App.config` chỉ cần sửa nếu bạn muốn cập nhật model `.edmx` từ database. `BUS/App.config` không cần sửa.
- Không sửa `bin/Debug/GUI.exe.config` khi đang phát triển, vì file này được sinh lại từ `App.config` khi build.
- Không commit mật khẩu SQL Server lên Git.

## Bước 5: Build và chạy

1. Mở **`QuanLyKhachSan/QuanLyKhachSan.sln`** bằng Visual Studio.
2. Trong Solution Explorer, chuột phải vào **GUI** → **Set as Startup Project**. BUS và DAL cũng được cấu hình là ứng dụng Windows nhưng không có cửa sổ để chạy.
3. Chọn cấu hình **Debug** và **Any CPU**.
4. Chuột phải vào Solution → **Restore NuGet Packages**, chờ tải xong rồi chọn **Build → Rebuild Solution**. Sau khi build, tạo thư mục `QuanLyKhachSan/bin/Debug/Res/` nếu chưa có, vì ứng dụng lưu ảnh đại diện vào đây và không tự tạo thư mục.
5. Nhấn **F5**, đăng nhập bằng `admin` / `admin123`.

### Định dạng ngày giờ của Windows

Mã nguồn gán sẵn ngày giờ kiểu Mỹ (`"10/02/2021"`, `"12:00 AM"`) nhưng lại đọc theo định dạng vùng của Windows. Để tránh nhầm ngày/tháng hoặc lỗi "Nhập đúng định dạng ngày giờ", nên đặt **Settings → Time & language → Language & region → Regional format** là **English (United States)**, rồi mở lại ứng dụng.

## Bước 6: Kiểm tra sau khi chạy

1. **Phòng**: thấy 5 phòng mẫu, chia theo 3 loại.
2. **Đặt Phòng**: mở form đặt phòng. Ngày mặc định luôn là 08/10/2021, nên hãy chọn **ngày kết thúc trước**, rồi mới chọn ngày bắt đầu. Chọn phòng, nhập khách hàng và lưu.
3. Quay lại **Phòng**: chọn ngày và giờ **nằm trong khoảng vừa đặt**. Màn hình này mặc định ở năm 2021, nên nếu không đổi ngày sẽ thấy tất cả đều là phòng trống.
4. Bấm vào phòng đã đặt → **Nhận phòng** → **Lưu**.
5. Mở lại phòng → **Thêm dịch vụ** → lưu.
6. Bấm **Thanh toán**. Hóa đơn được ghi vào database **ngay khi cửa sổ hóa đơn mở ra**, không có bước xác nhận.

Tiền phòng tính theo giờ nếu thời gian thuê dưới 24 giờ, từ 24 giờ trở lên tính theo ngày.

## 7. Cài lên máy khác không có Visual Studio

1. Trong Visual Studio, chọn cấu hình **Release** → **Rebuild Solution**.
2. Chép toàn bộ thư mục `QuanLyKhachSan/bin/Release/` sang máy đích.
3. Tạo thư mục con `Res` cạnh `GUI.exe`. Ứng dụng lưu ảnh đại diện vào đây và không tự tạo thư mục.
4. Cài **.NET Framework 4.7.2 Runtime** trở lên nếu máy chưa có.
5. Sửa `data source` trong `GUI.exe.config` cho đúng SQL Server, rồi chạy `GUI.exe`. Nếu tạo shortcut, ô **Start in** phải trỏ tới thư mục chứa `GUI.exe`.

Nếu SQL Server nằm trên máy khác trong mạng LAN:

- Bật **TCP/IP** trong SQL Server Configuration Manager và khởi động lại dịch vụ SQL Server.
- Mở cổng SQL Server trên Windows Firewall (mặc định TCP 1433). Với named instance như `SQLEXPRESS`, cần bật thêm **SQL Server Browser** và mở UDP 1434, hoặc đặt cổng cố định.
- Dùng tài khoản SQL Server riêng, chỉ có quyền đọc/ghi trên `QLKhachSan`, không dùng `sa`.

## 8. Lỗi thường gặp

| Hiện tượng | Cách xử lý |
|---|---|
| `The underlying provider failed on Open`, hoặc ứng dụng tắt khi bấm Đăng nhập | Kiểm tra dịch vụ SQL Server đang chạy và `data source` ở Bước 4. Màn hình đăng nhập không bắt lỗi kết nối nên ứng dụng sẽ dừng |
| `Cannot open database "QLKhachSan"` | Chưa chạy Bước 3, hoặc tài khoản Windows không có quyền trên database |
| `Invalid object name 'dbo...'` | Script 3.1 chưa chạy hết hoặc chạy nhầm database |
| `No connection string named 'QLKhachSanEntities'` | Kiểm tra GUI là Startup Project và tên chuỗi kết nối chưa bị đổi |
| "Không tồn tại tài khoản mật khẩu" | Chưa chạy script 3.2, hoặc mật khẩu lưu không phải MD5 |
| Đăng nhập được nhưng menu trống | `CapDoQuyen` phải là 1 hoặc 2 |
| `This project references NuGet package(s) that are missing` | Restore NuGet Packages rồi Rebuild |
| `Reference assemblies for .NETFramework,Version=v4.7.2 were not found` | Cài .NET Framework 4.7.2 targeting pack |
| `Couldn't process file ... Internet or Restricted zone` | Unblock file ZIP rồi giải nén lại (Bước 1) |
| "Không tồn tại file ảnh của nhân viên" | Thiếu ảnh trong thư mục `Res` cạnh `GUI.exe`. Đặt `avatar = NULL` để dùng ảnh mặc định |
| Đổi ảnh đại diện báo lỗi không tìm thấy đường dẫn | Tạo thư mục `Res` cạnh `GUI.exe` |
| Không xóa được nhân viên hoặc phiếu thuê | Bản ghi đang được tài khoản, hóa đơn hoặc dịch vụ tham chiếu. Ứng dụng không hiện nguyên nhân cụ thể |

## 9. Giới hạn hiện tại của mã nguồn

Đây là hành vi của code hiện tại, không phải lỗi cài đặt:

- Mục **Hóa đơn** đang mở màn hình **quản lý nhân viên**. Vì vậy tài khoản cấp 2 cũng xem và sửa được nhân viên.
- Các mục **QL nhân viên, QL phòng, QL dịch vụ, QL tiện nghi, Thống kê** chưa được nối với màn hình nào. Khi bấm, chỉ tiêu đề thay đổi.
- Mật khẩu dùng MD5 không có salt, không đủ an toàn cho môi trường thật.
