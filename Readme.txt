CÀI ĐẶT THƯ VIỆN HỖ TRỢ TRONG DỰ ÁN

I. Cài đặt CodeMaid
- CodeMaid là một extension (tiện ích mở rộng) miễn phí dành cho Visual Studio, chuyên dùng để dọn dẹp, sắp xếp và chuẩn hóa mã nguồn (C#, C++, VB.NET, JSON, XML, HTML, CSS...) một cách tự động.

II.1. Trong "3 - Domain" =>> "TbsCoreApp.Data" =>> "Dependencies" cài đặt thêm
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
			
II.2. Trong "3 - Domain" =>> "TbsCoreApp.Data.EF" =>> "Dependencies" cài đặt thêm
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
			
III. Trong "2 - Application" =>> "TbsCoreApp.Application" =>> "Dependencies" cài đặt thêm
	1. "AutoMapper"
		- Mục đích: Là thư viện hỗ trợ tự động ánh xạ (mapping) và chuyển đổi dữ liệu qua lại giữa các kiểu đối tượng (Object) có cấu trúc tương tự nhau trong ứng dụng, đặc biệt là giữa Entity (đối tượng CSDL) và DTO / ViewModel (đối tượng truyền dữ liệu / giao diện).
		- Chức năng chính:
			+ Tự động chuyển đổi dữ liệu: Tự động copy giá trị từ các thuộc tính của đối tượng nguồn sang đối tượng đích dựa trên tên thuộc tính trùng nhau chỉ với một dòng lệnh (_mapper.Map<Target>(source)).
			+ Loại bỏ code thủ công (Boilerplate Code): Thay thế toàn bộ đoạn code gán thủ công từng thuộc tính (target.Name = source.Name), giúp code gọn gàng, sạch sẻ và giảm thiểu sai sót khi thêm/sửa thuộc tính.
			+ Tự động làm phẳng dữ liệu (Flattening): Tự động truy cập và ánh xạ các thuộc tính lồng nhau (nested objects), ví dụ: tự động lấy giá trị Product.Category.Name để gán vào thuộc tính CategoryName trong ProductViewModel.
			+ Bảo vệ dữ liệu nhạy cảm: Giúp lọc bỏ các thông tin bảo mật của Entity (như PasswordHash, SecurityStamp) trước khi gửi dữ liệu về phía Client/API bằng cách chỉ ánh xạ các trường được định nghĩa trong DTO.
			+ Quản lý cấu hình tập trung: Cho phép gom toàn bộ các quy tắc chuyển đổi dữ liệu vào các lớp cấu hình (Profile), giúp dễ dàng bảo trì, mở rộng và tái sử dụng ở nhiều nơi trong dự án.