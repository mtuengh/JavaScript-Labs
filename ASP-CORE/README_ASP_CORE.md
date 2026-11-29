# ASP.NET Core MVC – Website cửa hàng trực tuyến

Bài tập cá nhân môn **Phát triển ứng dụng TMĐT** – xây dựng website cửa hàng trực tuyến bằng ASP.NET Core MVC.

## 1. Thông tin dự án

- **Sinh viên:** Nguyễn Hiếu Minh Tuệ
- **MSSV:** 31241024317
- **Giảng viên:** TS. Nguyễn Mạnh Tuấn
- **Repository:** https://github.com/mtuengh/JavaScript-Labs
- **Thư mục dự án:** `ASP-CORE/`
- **Website triển khai:** http://minhtue31241024317.somee.com

## 2. Công nghệ sử dụng

- C# và ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- HTML, CSS, JavaScript, Bootstrap
- Session để lưu giỏ hàng
- Hosting Somee

## 3. Chức năng chính

- Đăng ký, đăng nhập và đăng xuất người dùng bằng ASP.NET Core Identity.
- Quản lý thể loại (Genre).
- Quản lý phim/sản phẩm (Movie): xem danh sách, thêm, xem chi tiết, chỉnh sửa và xóa.
- Tải lên và hiển thị ảnh sản phẩm; ảnh được lưu trong `wwwroot/images`.
- Giỏ hàng: thêm sản phẩm, thay đổi số lượng, xóa sản phẩm và tính tổng tiền.
- Checkout: nhập thông tin giao hàng và xử lý thông tin đơn hàng.
- Lưu dữ liệu sản phẩm, thể loại và đơn hàng bằng SQL Server thông qua Entity Framework Core.

**Lưu ý:** Email xác nhận và các chức năng phụ thuộc SMTP cần được kiểm tra theo cấu hình tài khoản/hosting thực tế; không xem là đã hoạt động nếu chưa gửi thử thành công.

## 4. Cấu trúc thư mục

```text
ASP-CORE/
├── README.md
├── .gitignore
├── SourceCode/
│   ├── Areas/
│   ├── Controllers/
│   ├── Data/
│   ├── Extension/
│   ├── Migrations/
│   ├── Models/
│   ├── Views/
│   ├── wwwroot/
│   ├── appsettings.example.json
│   ├── Program.cs
│   └── 31241024317_NguyenHieuMinhTue.csproj
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
    └── images/
```

## 5. Cấu hình cơ sở dữ liệu

Ứng dụng sử dụng SQL Server. Trước khi chạy, tạo/cấu hình chuỗi kết nối `DefaultConnection` trong `appsettings.json` hoặc dùng User Secrets/biến môi trường.

Ví dụ cấu hình **không chứa thông tin đăng nhập thật**:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<SERVER>;Database=<DATABASE>;User Id=<USER>;Password=<PASSWORD>;TrustServerCertificate=True"
  }
}
```

Không đưa mật khẩu SQL Server, Gmail App Password hoặc chuỗi kết nối thật lên GitHub. Chỉ commit file cấu hình mẫu đã thay thông tin nhạy cảm bằng placeholder.

## 6. Khôi phục package và chạy ứng dụng

Mở terminal tại thư mục `SourceCode`, sau đó chạy:

```bash
dotnet restore
dotnet build
dotnet run
```

Mở địa chỉ localhost được hiển thị trong terminal để kiểm tra website.

Nếu cần cập nhật cơ sở dữ liệu bằng Entity Framework Core và môi trường đã cài công cụ `dotnet-ef`, chạy:

```bash
dotnet ef database update
```

## 7. Triển khai

Dự án được publish ở cấu hình Release:

```bash
dotnet publish -c Release -o ./publish
```

Đóng gói nội dung thư mục `publish` thành archive và tải lên File Manager của Somee để giải nén vào thư mục website.

- **Hosting:** Somee
- **Địa chỉ website:** http://minhtue31241024317.somee.com

Nếu website không truy cập được, kiểm tra trạng thái ứng dụng, cấu hình runtime, `web.config`, chuỗi kết nối và log khởi động trên hosting.

## 8. Bảo mật và lưu ý

- Không commit `appsettings.json` có mật khẩu thật.
- Không commit Gmail App Password, token hoặc khóa bí mật.
- Không đưa dữ liệu cá nhân/thanh toán thật của người khác vào dữ liệu kiểm thử.
- Không cần đưa các thư mục build/publish như `bin/`, `obj/`, `publish/` hoặc file archive dung lượng lớn lên repository nếu không được yêu cầu.
- Báo cáo và ảnh minh chứng được lưu trong `Report/` và `Report/images/`.
