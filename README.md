# 🅿️ Hệ Thống Quản Lý Bãi Đỗ Xe (Parking Lot Management)

![Platform](https://img.shields.io/badge/Platform-Windows%20Desktop-0078D6?logo=windows)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?logo=dotnet)
![Language](https://img.shields.io/badge/Language-C%23%20WinForms-239120?logo=csharp)
![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver)
![License](https://img.shields.io/badge/License-MIT-green)

Ứng dụng desktop quản lý hoạt động ra/vào, sơ đồ vị trí đỗ xe, nhân viên và doanh thu bãi đỗ xe được xây dựng bằng **C# Windows Forms** và **Microsoft SQL Server (ADO.NET + Stored Procedures)**.

> **Bối cảnh dự án:** Khởi nguồn từ đồ án môn *Phát triển ứng dụng mã nguồn mở* (ứng dụng kiến thức CSDL), sau đó được mình tái cấu trúc thư mục, chuẩn hóa SQL script, khắc phục lỗi logic/rò rỉ tài nguyên và tối ưu hóa lại cho mục đích lưu trữ & giới thiệu trong portfolio cá nhân.

---

## ✨ Tính năng chính

- **Sơ đồ bãi đỗ xe trực quan (75 vị trí):**
  - Chia 3 khu vực độc lập: **Khu A** (Xe ô tô — 20.000đ/ngày), **Khu B** (Xe máy — 10.000đ/ngày), **Khu C** (Xe đạp — 5.000đ/ngày), mỗi khu 25 ô.
  - Hiển thị trạng thái trực quan theo màu sắc: 🟢 Trống · ⬜ Đang có xe · 🟡 Đang chọn.
- **Nhận xe vào & Trả xe ra:**
  - Tự động điền loại xe và đơn giá khi chọn ô đỗ.
  - Xử lý qua Stored Procedures (`ThemXeVao`, `TraXeRa`) kèm `TRANSACTION` để đồng bộ trạng thái vé xe và vị trí đỗ.
  - Tự động tính cước theo số ngày gửi khi trả xe.
- **Tìm kiếm xe đang gửi:** Tra cứu theo **Mã vé** hoặc **Biển số** và tự động tô sáng đúng ô xe đang đỗ trên sơ đồ.
- **Danh sách xe trong bãi:** Xem toàn bộ xe đang gửi hiện tại (`Thoigiantra IS NULL`).
- **Quản lý nhân viên:** Thêm, sửa, xóa nhân viên, chọn nhanh dòng trên bảng và phân ca làm việc nhiều ca trong tuần.
- **Báo cáo doanh thu & Xuất Excel:** Xem lịch sử vé xe và xuất dữ liệu ra tệp `.xlsx`.

---

## 🛠️ Công nghệ sử dụng

| Thành phần | Công nghệ |
| :--- | :--- |
| Ngôn ngữ & UI | C#, Windows Forms (.NET Framework 4.8) |
| Cơ sở dữ liệu | Microsoft SQL Server (SQL Express / SSMS) |
| Truy cập dữ liệu | ADO.NET (`System.Data.SqlClient`), Parameterized Queries, Stored Procedures |
| Xuất báo cáo | `Microsoft.Office.Interop.Excel` |
| IDE | Visual Studio 2022 |

---

## 🗄️ Thiết kế cơ sở dữ liệu

```mermaid
erDiagram
    KhuVucDo ||--o{ ViTriDo : "chứa"
    ViTriDo  ||--o{ VeXe    : "được gán"

    KhuVucDo {
        varchar(1) Makhuvuc PK
        int Succhua
        nvarchar(20) Loaixe
    }

    ViTriDo {
        varchar(3) Mavitri PK
        varchar(1) Makhuvuc FK
        bit Trangthai
    }

    VeXe {
        int Mave PK
        datetime Thoigiannhan PK
        varchar(15) Bienso
        nvarchar(20) Loaixe
        nvarchar(30) Mauxe
        varchar(3) Vitri FK
        int Dongia
        int Giave
        datetime Thoigiantra
    }

    NhanVien {
        varchar(50) Taikhoan PK
        nvarchar(50) Hoten
        int Namsinh
        nvarchar(250) Calamviec
        varchar(100) Matkhau
    }
```

**Stored Procedures chính (`database/init.sql`):**
- `ThemXeVao` / `TraXeRa`: Ghi nhận vé xe vào, tính tiền vé trả ra và cập nhật trạng thái vị trí đỗ trong transaction.
- `ThemNhanVien` / `SuaNhanVien` / `XoaNhanVien`: Các thao tác CRUD cho bảng nhân viên.

---

## 📁 Cấu trúc thư mục

```text
Quan_Ly_Bai_Do_Xe/
├── Data/
│   └── Database.cs                 # Lớp kết nối SQL Server (đọc từ App.config, using Dispose)
├── Forms/
│   ├── formMain.cs                 # Giao diện chính & điều hướng sidebar
│   ├── formBDX.cs                  # Danh sách xe hiện đang trong bãi
│   ├── formXe_Ra_Vao.cs            # Sơ đồ 75 vị trí đỗ, nhận/trả xe & tìm kiếm
│   ├── formQL_Nhan_Vien.cs         # Quản lý thông tin & ca làm việc nhân viên
│   └── formQL_Doanh_Thu.cs         # Lịch sử vé xe & xuất báo cáo Excel
├── Properties/                     # AssemblyInfo, Resources, Settings
├── Resources/                      # Các icon giao diện đang sử dụng
├── database/
│   └── init.sql                    # Script khởi tạo DB, bảng, Stored Procedures & dữ liệu mẫu
├── docs/
│   └── screenshots/                # Thư mục lưu ảnh chụp màn hình ứng dụng
├── App.config                      # Cấu hình chuỗi kết nối SQL Server
├── packages.config                 # Khai báo gói NuGet
├── Quan_Ly_Bai_Do_Xe.csproj
├── Quan_Ly_Bai_Do_Xe.sln
├── .gitignore
├── LICENSE
└── README.md
```

---

## 📸 Giao diện ứng dụng

> *(Bạn có thể chụp ảnh màn hình khi chạy ứng dụng và lưu vào thư mục `docs/screenshots/` theo tên tương ứng rồi bỏ dấu comment bên dưới để hiển thị trực tiếp trên GitHub.)*

<!--
| Sơ đồ bãi đỗ & Xe ra/vào | Danh sách xe trong bãi |
| :---: | :---: |
| ![Sơ đồ bãi đỗ](docs/screenshots/parking-map.png) | ![Xe trong bãi](docs/screenshots/parking-list.png) |

| Quản lý nhân viên | Thống kê doanh thu |
| :---: | :---: |
| ![Nhân viên](docs/screenshots/employees.png) | ![Doanh thu](docs/screenshots/revenue.png) |
-->

---

## 🚀 Hướng dẫn cài đặt & chạy dự án

### Yêu cầu môi trường
- **Windows** + **Visual Studio 2019 / 2022** (có workload *.NET desktop development*).
- **Microsoft SQL Server** (Express / Developer) & **SSMS**.
- **Microsoft Excel** *(chỉ cần khi sử dụng tính năng xuất file `.xlsx`)*.

### Các bước thực hiện

1. **Clone repository:**
   ```bash
   git clone https://github.com/hiimtrongvinh/parking-lot-management.git
   cd parking-lot-management
   ```

2. **Khởi tạo cơ sở dữ liệu:**
   - Mở **SQL Server Management Studio (SSMS)**.
   - Mở và chạy toàn bộ tệp [`database/init.sql`](database/init.sql).
   - Script sẽ tự động tạo database `QuanLyBaiDoXe`, các bảng, Stored Procedures và dữ liệu khởi tạo (3 khu vực A/B/C, 75 vị trí đỗ và dữ liệu nhân viên mẫu).

3. **Cấu hình chuỗi kết nối:**
   - Mở tệp [`App.config`](App.config) và chỉnh lại tên `Server` theo máy của bạn (mặc định là `.\SQLEXPRESS`):
     ```xml
     <connectionStrings>
       <add name="QuanLyBaiDoXe"
            connectionString="Server=.\SQLEXPRESS;Database=QuanLyBaiDoXe;Integrated Security=True;"
            providerName="System.Data.SqlClient" />
     </connectionStrings>
     ```

4. **Build & Chạy ứng dụng:**
   - Mở `Quan_Ly_Bai_Do_Xe.sln` bằng Visual Studio.
   - Thực hiện **Restore NuGet Packages** (chuột phải vào Solution → *Restore NuGet Packages*).
   - Nhấn **F5** (hoặc *Start*) để khởi chạy ứng dụng.

---

## 🔧 Hướng phát triển tiếp theo

- [ ] Bổ sung màn hình **Đăng nhập & Phân quyền** (Admin / Nhân viên) kèm mã hóa mật khẩu (`BCrypt` / `PBKDF2`).
- [ ] Thay thế `Microsoft.Office.Interop.Excel` bằng thư viện mã nguồn mở **ClosedXML** để xuất Excel không cần cài đặt Microsoft Office.
- [ ] Thêm bộ lọc doanh thu theo khoảng thời gian (ngày / tháng / loại xe) và biểu đồ trực quan.
- [ ] Bổ sung in vé xe / quét mã QR hoặc biển số.

---

## 👤 Tác giả & Giấy phép

- **Tác giả:** Nguyễn Trọng Vinh ([@hiimtrongvinh](https://github.com/hiimtrongvinh))
- Dự án được phát hành theo giấy phép **MIT** — xem chi tiết tại tệp [LICENSE](LICENSE).
