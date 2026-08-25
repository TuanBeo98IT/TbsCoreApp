1. Cài đặt CodeMaid
- CodeMaid là một extension (tiện ích mở rộng) miễn phí dành cho Visual Studio, chuyên dùng để dọn dẹp, sắp xếp và chuẩn hóa mã nguồn (C#, C++, VB.NET, JSON, XML, HTML, CSS...) một cách tự động.

2. Trong "3 - Domain" =>> "TbsCoreApp.Data" =>> "Dependencies" cài đặt thêm
	1. "Microsoft.EntityFrameworkCode.SqlServer"
		- Công dụng: Thư viện (Provider) giúp Entity Framework Core làm việc trực tiếp với hệ quản trị cơ sở dữ liệu Microsoft SQL Server.
		- Tác dụng: Chuyển đổi các câu lệnh C# (LINQ) thành câu lệnh SQL chuẩn để truy vấn, thêm, sửa, xóa dữ liệu trong SQL Server.
	2. "Microsoft.EntityFrameworkCode"
		- Công dụng: Thư viện lõi (Core) của Entity Framework Core — công cụ ORM (Object-Relational Mapping) chính của .NET.
		- Tác dụng: Cung cấp các lớp cơ bản như DbContext, DbSet để ánh xạ các bảng (Tables) trong Database thành các đối tượng Class C# trong code.
	3. "Microsoft.EntityFrameworkCode.Tools"
		- Công dụng: Bộ công cụ hỗ trợ quản lý Database thông qua dòng lệnh trong Visual Studio (Package Manager Console).
		- Tác dụng: Cho phép bạn chạy các lệnh Migration như Add-Migration, Update-Database để tự động tạo/cập nhật bảng dưới Database từ code C#.
	4. "Microsoft.Extensions.Configuration"
		- Công dụng: Thư viện quản lý cấu hình hệ thống.
		- Tác dụng: Giúp ứng dụng đọc các thiết lập (như chuỗi kết nối Database ConnectionString, AppSettings...) từ các file cấu hình như appsettings.json, biến môi trường hoặc file XML.