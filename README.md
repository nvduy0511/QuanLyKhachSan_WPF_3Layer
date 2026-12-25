<div align="center">

<img src="QuanLyKhachSan/Res/Home3.png" alt="DVL Luxurious Hotel" width="100%">

# 🏨 Quản lý khách sạn

**Ứng dụng desktop WPF cho lễ tân và quản lý khách sạn: từ đặt phòng, nhận phòng, gọi dịch vụ đến trả phòng, in hóa đơn và thống kê doanh thu.**

![C#](https://img.shields.io/badge/C%23-WPF-512BD4)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-6.4.4-68217A)
![SQL Server](https://img.shields.io/badge/SQL_Server-2012+-CC2927)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)

[Tính năng](#-tính-năng) · [Kiến trúc](#-kiến-trúc) · [Bắt đầu nhanh](#-bắt-đầu-nhanh) · [Phân quyền](#-phân-quyền) · [Tài liệu](#-tài-liệu)

</div>

---

## ✨ Tính năng

### Lễ tân

- **Sơ đồ phòng theo thời gian thực**: tự cập nhật mỗi phút, lọc theo trạng thái, loại phòng và tình trạng dọn dẹp. Chọn ngày giờ khác để xem trước lịch phòng.
- **Đặt nhiều phòng trong một phiếu**: chỉ liệt kê phòng còn trống trong khoảng thời gian khách cần.
- **Điều chỉnh lịch đặt**: đổi ngày giờ của phòng đã đặt, tự chặn nếu trùng lịch với khách khác.
- **Dịch vụ phòng**: thêm dịch vụ và số lượng cho phòng đang thuê.
- **Xem bill tạm tính**: báo tiền cho khách bất cứ lúc nào mà chưa cần lập hóa đơn.
- **Trả phòng sớm**: tính lại tiền theo thời gian ở thực tế.
- **Hóa đơn**: lập, in, tìm kiếm và xem lại.

### Quản lý

- **Thống kê doanh thu** bằng biểu đồ và **báo cáo danh sách hóa đơn** theo tháng.
- **Quản lý danh mục**: phòng, loại phòng, dịch vụ, loại dịch vụ, tiện nghi, khách hàng.
- **Quản lý nhân sự**: nhân viên, tài khoản và ba cấp quyền.

### Vòng đời một lượt thuê

```mermaid
stateDiagram-v2
    direction LR
    state "Phòng đã đặt" as DaDat
    state "Phòng đang thuê" as DangThue
    state "Đã thanh toán" as DaThanhToan

    [*] --> DaDat: Đặt phòng
    DaDat --> DaDat: Điều chỉnh lịch
    DaDat --> DangThue: Nhận phòng
    DangThue --> DangThue: Thêm dịch vụ / Xem bill
    DangThue --> DaThanhToan: Trả phòng, lập hóa đơn
    DaThanhToan --> [*]
```

**Cách tính tiền phòng:** dưới 24 giờ tính theo giờ, từ 24 giờ trở lên tính theo ngày. Khi khách trả sớm, tiền giờ tối thiểu là 1 giờ và không vượt quá giá một ngày.

## 🏗 Kiến trúc

Solution tách thành ba project theo mô hình 3 lớp:

```mermaid
flowchart LR
    GUI["<b>GUI</b><br/>WPF, Material Design<br/>LiveCharts, ReportViewer"]
    BUS["<b>BUS</b><br/>Xử lý nghiệp vụ"]
    DAL["<b>DAL</b><br/>Entity Framework 6<br/>Database First"]
    DB[("SQL Server<br/>QLKhachSan")]
    GUI --> BUS --> DAL --> DB
```

```text
.
├── docs/                    Tài liệu
└── QuanLyKhachSan/
    ├── QuanLyKhachSan.sln   Mở file này bằng Visual Studio
    ├── GUI.csproj           Project giao diện, dùng để khởi động
    ├── App.config           Chuỗi kết nối database
    ├── View/                Cửa sổ và form
    ├── UserControls/        Các màn hình trong menu chính
    ├── BUS/                 Lớp nghiệp vụ
    └── DAL/                 Lớp dữ liệu, model .edmx và DTO
```

<details>
<summary><b>Sơ đồ cơ sở dữ liệu (13 bảng)</b></summary>

```mermaid
erDiagram
    LoaiPhong ||--o{ Phong : "phân loại"
    Phong ||--o{ CT_TienNghi : "trang bị"
    TienNghi ||--o{ CT_TienNghi : "thuộc"
    KhachHang ||--o{ PhieuThue : "đặt"
    NhanVien ||--o{ PhieuThue : "lập"
    PhieuThue ||--o{ CT_PhieuThue : "gồm"
    Phong ||--o{ CT_PhieuThue : "được thuê"
    CT_PhieuThue ||--o{ CT_SDDichVu : "sử dụng"
    DichVu ||--o{ CT_SDDichVu : "được gọi"
    LoaiDV ||--o{ DichVu : "phân loại"
    CT_PhieuThue ||--o{ HoaDon : "thanh toán"
    NhanVien ||--o{ HoaDon : "lập"
    NhanVien ||--o{ TaiKhoan : "sở hữu"
```

</details>

## 🚀 Bắt đầu nhanh

**Cần có:** Windows 10/11, Visual Studio 2019 trở lên (workload *.NET desktop development*, .NET Framework 4.7.2 targeting pack), SQL Server 2012 trở lên và SSMS.

1. **Lấy mã nguồn**

   ```bash
   git clone https://github.com/nvduy0511/QuanLyKhachSan_WPF_3Layer.git
   ```

2. **Tạo database**: chạy lần lượt các script 3.1, 3.2 và 3.3 trong [hướng dẫn triển khai](docs/HUONG_DAN_TRIEN_KHAI.md#bước-3-tạo-database) bằng SSMS.

3. **Sửa chuỗi kết nối** trong `QuanLyKhachSan/App.config`, thay `data source` bằng tên SQL Server của bạn:

   ```text
   data source=.\SQLEXPRESS
   ```

4. **Chạy**: mở `QuanLyKhachSan/QuanLyKhachSan.sln`, chuột phải vào Solution chọn **Restore NuGet Packages**, đặt **GUI** làm Startup Project rồi nhấn `F5`.

5. **Đăng nhập** bằng tài khoản mẫu:

   | Tài khoản | Mật khẩu | Cấp quyền |
   |---|---|---|
   | `admin` | `admin123` | 1 |
   | `letan` | `letan123` | 2 |

> [!TIP]
> Nếu gặp lỗi định dạng ngày giờ, hãy đặt **Regional format** của Windows là *English (United States)* rồi mở lại ứng dụng.

## 🔐 Phân quyền

| Chức năng | Cấp 1 | Cấp 2 | Cấp 3 |
|---|:---:|:---:|:---:|
| Trang chủ, phòng, đặt phòng, hóa đơn, khách hàng | ✅ | ✅ | ✅ |
| Quản lý phòng, loại phòng, dịch vụ, loại dịch vụ, tiện nghi | ✅ | ✅ | – |
| Quản lý tài khoản, nhân viên, thống kê | ✅ | – | – |

> [!WARNING]
> Đây là project học tập. Mật khẩu đang băm bằng MD5 không có salt và quyền chỉ được kiểm tra ở menu, nên cần nâng cấp bảo mật trước khi dùng thật.

## 📚 Tài liệu

- [Hướng dẫn triển khai](docs/HUONG_DAN_TRIEN_KHAI.md): cài đặt, script database, đóng gói và xử lý lỗi thường gặp.
- [Báo cáo quản lý khách sạn](docs/Bao_cao_Quan_ly_Khach_San.docx): phân tích, thiết kế và kiểm thử.
