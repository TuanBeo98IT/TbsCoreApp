I. Cài đặt CodeMaid
- CodeMaid là một extension (tiện ích mở rộng) miễn phí dành cho Visual Studio, chuyên dùng để dọn dẹp, sắp xếp và chuẩn hóa mã nguồn (C#, C++, VB.NET, JSON, XML, HTML, CSS...) một cách tự động.

II. Trong "3 - Domain" =>> "TbsCoreApp.Data" =>> "Dependencies" cài đặt thêm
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
		
	5. "Microsoft.AspNetCore.Identity.EntityFrameworkCode"
		* ASP.NET Core Identity, được dùng để quản lý Xác thực (Authentication) và Phân quyền (Authorization) người dùng trong hệ thống.
		- Mục đích: Là cầu nối giúp lưu trữ toàn bộ dữ liệu quản lý tài khoản của gói Identity ở trên xuống cơ sở dữ liệu thông qua Entity Framework Core.
		- Chức năng chính:
			+ Cung cấp lớp IdentityDbContext chứa sẵn các bảng chuẩn để tạo cấu trúc DB.
			+ Tự động sinh ra các bảng quản lý người dùng dưới SQL Server (như AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims...).
			+ Giúp bạn thực hiện các thao tác CRUD người dùng và phân quyền trực tiếp xuống Database mà không cần tự viết câu lệnh SQL hay thiết kế lại các bảng User/Role từ đầu.
			
III. Trong "3 - Domain" =>> "TbsCoreApp.Data.EF" =>> "Dependencies" cài đặt thêm
	1. "Microsoft.AspNetCore.Identity"
		* ASP.NET Core Identity, được dùng để quản lý Xác thực (Authentication) và Phân quyền (Authorization) người dùng trong hệ thống.
		- Mục đích: Cung cấp các giao diện (interface) và lớp xử lý logic nghiệp vụ về quản lý tài khoản.
		- Chức năng chính:
			+ Quản lý đăng ký, đăng nhập, đăng xuất và đổi mật khẩu.
			+ Tự động mã hóa (hash) mật khẩu để đảm bảo an toàn.
			+ Xử lý xác thực 2 yếu tố (2FA), gửi email xác nhận tài khoản, quên mật khẩu.
			+ Cung cấp các dịch vụ cốt lõi như UserManager<T> (quản lý User) và RoleManager<T> (quản lý Quyền).
	2. "Microsoft.AspNetCore.Identity.EntityFrameworkCode"
		* ASP.NET Core Identity, được dùng để quản lý Xác thực (Authentication) và Phân quyền (Authorization) người dùng trong hệ thống.
		- Mục đích: Là cầu nối giúp lưu trữ toàn bộ dữ liệu quản lý tài khoản của gói Identity ở trên xuống cơ sở dữ liệu thông qua Entity Framework Core.
		- Chức năng chính:
			+ Cung cấp lớp IdentityDbContext chứa sẵn các bảng chuẩn để tạo cấu trúc DB.
			+ Tự động sinh ra các bảng quản lý người dùng dưới SQL Server (như AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims...).
			+ Giúp bạn thực hiện các thao tác CRUD người dùng và phân quyền trực tiếp xuống Database mà không cần tự viết câu lệnh SQL hay thiết kế lại các bảng User/Role từ đầu.