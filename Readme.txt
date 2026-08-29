CÀI ĐẶT THƯ VIỆN HỖ TRỢ TRONG DỰ ÁN

I. Cài đặt CodeMaid
- CodeMaid là một extension (tiện ích mở rộng) miễn phí dành cho Visual Studio, chuyên dùng để dọn dẹp, sắp xếp và chuẩn hóa mã nguồn (C#, C++, VB.NET, JSON, XML, HTML, CSS...) một cách tự động.

II. Trong "1 - Presentation" =>> "TbsCoreApp" =>> "Dependencies" cài đặt thêm
	1. "AutoMapper.Extensions.Microsoft.DependencyInjection"
		- Mục đích
			+ Đăng ký tự động (Auto-Registration): Giúp tự động quét (scan) các lớp cấu hình ánh xạ (Profile) trong assembly và đăng ký chúng vào bộ container DI (IServiceCollection).
			+ Quản lý Vòng đời (Lifetime Management): Quản lý instance của IMapper dưới dạng Transient hoặc Scoped/Singleton một cách tối ưu, giúp lập trình viên có thể dễ dàng tiêm (inject) IMapper vào Controllers, Services hoặc Repositories.
			+ Giảm thiểu boilerplate code: Loại bỏ việc phải khởi tạo manual MapperConfiguration và đăng ký từng Profile thủ công trong Program.cs / Startup.cs.
		- Chức năng chính
			+ Tự động quét và đăng ký Profile: Chỉ cần chỉ định assembly chứa các lớp kế thừa Profile, thư viện sẽ tự động tìm và nạp toàn bộ cấu hình ánh xạ.
			+ Cung cấp Service IMapper: Cung cấp interface IMapper cho container DI, cho phép bạn tiêm vào constructor ở bất kỳ đâu trong ứng dụng.
			+ Hỗ trợ Dependency Injection trong Profile / Value Resolvers: Nếu các lớp ánh xạ tùy biến (IValueResolver, ITypeConverter) của bạn cần gọi thêm các dịch vụ khác (như DbContext, ILogger), thư viện này sẽ tự động giải quyết (resolve) các dependency đó thông qua DI container.
	2. "Microsoft.Extensions.Logging"
		- Mục đích: Cung cấp cơ chế ghi lại lịch sử hoạt động, lỗi (errors), cảnh báo (warnings), thông tin hệ thống (information) hoặc quá trình truy cập của người dùng trong ứng dụng ASP.NET Core.
		- Chức năng: Tích hợp trực tiếp vào hệ thống Dependency Injection (DI) để inject giao diện ILogger<T> vào Controller/Service (như đoạn code ILogger<LoginController> bạn đã khai báo trong LoginController.cs). Thư viện này hỗ trợ ghi log ra Console, Debug window, EventLog hoặc đẩy log sang các thư viện bên thứ 3 (Serilog, NLog, Log4Net).
	3. "Microsoft.Extensions.Logging.Abstractions"
		- Mục đích: Cung cấp lớp giao diện dùng chung (như ILogger, ILogger<TCategoryName>, ILoggerFactory) cho ứng dụng và các thư viện class library mà không cần phụ thuộc vào cài đặt ghi log cụ thể.
		- Chức năng:
			+ Khai báo giao diện ILogger<T> để inject vào các Controller hoặc Service (như ILogger<LoginController> trong code ASP.NET Core).
			+ Giúp tách rời phần code nghiệp vụ khỏi cơ chế ghi log thực tế, cho phép dễ dàng chuyển đổi hoặc tích hợp các công cụ ghi log khác (Serilog, NLog, Console, File) mà không cần sửa mã nguồn ứng dụng.
	4. "Serilog.Extensions.Logging.File"
		- Mục đích: Cung cấp giải pháp ghi log ra file cực kỳ gọn nhẹ, cấu hình nhanh chóng cho các ứng dụng .NET Core / ASP.NET Core mà không cần phải thiết lập Serilog phức tạp từ đầu.
		- Chức năng:
			+ Thêm phương thức .AddFile() vào ILoggerFactory hoặc ILoggingBuilder trong Startup.cs / Program.cs.
			+ Tự động tạo tệp log theo ngày (Rolling file), tự động dọn dẹp các tệp log cũ theo cấu hình giới hạn dung lượng hoặc số lượng file.
			+ Định dạng thông tin log rõ ràng theo ngày/giờ, cấp độ log (Information, Warning, Error), tên Category và thông điệp lỗi.

III. Trong "2 - Application" =>> "TbsCoreApp.Application" =>> "Dependencies" cài đặt thêm
	1. "AutoMapper"
		- Mục đích: Là thư viện hỗ trợ tự động ánh xạ (mapping) và chuyển đổi dữ liệu qua lại giữa các kiểu đối tượng (Object) có cấu trúc tương tự nhau trong ứng dụng, đặc biệt là giữa Entity (đối tượng CSDL) và DTO / ViewModel (đối tượng truyền dữ liệu / giao diện).
		- Chức năng chính:
			+ Tự động chuyển đổi dữ liệu: Tự động copy giá trị từ các thuộc tính của đối tượng nguồn sang đối tượng đích dựa trên tên thuộc tính trùng nhau chỉ với một dòng lệnh (_mapper.Map<Target>(source)).
			+ Loại bỏ code thủ công (Boilerplate Code): Thay thế toàn bộ đoạn code gán thủ công từng thuộc tính (target.Name = source.Name), giúp code gọn gàng, sạch sẻ và giảm thiểu sai sót khi thêm/sửa thuộc tính.
			+ Tự động làm phẳng dữ liệu (Flattening): Tự động truy cập và ánh xạ các thuộc tính lồng nhau (nested objects), ví dụ: tự động lấy giá trị Product.Category.Name để gán vào thuộc tính CategoryName trong ProductViewModel.
			+ Bảo vệ dữ liệu nhạy cảm: Giúp lọc bỏ các thông tin bảo mật của Entity (như PasswordHash, SecurityStamp) trước khi gửi dữ liệu về phía Client/API bằng cách chỉ ánh xạ các trường được định nghĩa trong DTO.
			+ Quản lý cấu hình tập trung: Cho phép gom toàn bộ các quy tắc chuyển đổi dữ liệu vào các lớp cấu hình (Profile), giúp dễ dàng bảo trì, mở rộng và tái sử dụng ở nhiều nơi trong dự án.
			
IV.1. Trong "3 - Domain" =>> "TbsCoreApp.Data" =>> "Dependencies" cài đặt thêm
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
			
IV.2. Trong "3 - Domain" =>> "TbsCoreApp.Data.EF" =>> "Dependencies" cài đặt thêm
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
	3. "Microsoft.EntityFrameworkCore.Tools"
		* Thư viện này cung cấp các lệnh quản lý Entity Framework Core trực tiếp trong cửa sổ Package Manager Console của Visual Studio:
		- Quản lý Migration: Cho phép chạy lệnh Add-Migration <Tên> để tạo file Migration và Remove-Migration để xóa Migration gần nhất.
		- Cập nhật Database: Cho phép chạy lệnh Update-Database để áp dụng các thay đổi từ mã C# vào SQL Server.
		- Scaffold Database: Hỗ trợ tạo tự động các lớp Model/DbContext từ một cơ sở dữ liệu SQL Server có sẵn bằng lệnh Scaffold-DbContext.
	4. "Microsoft.Extensions.Configuration.FileExtensions"
		- Mục đích: cung cấp các lớp cơ sở (base class) và phương thức mở rộng (extension methods) làm nền tảng cho việc đọc cấu hình từ tập tin hệ thống (file-based configuration).
		- Chức năng chính:
			+ Định nghĩa phương thức .SetBasePath(...) để chỉ định thư mục chứa file cấu hình.
			+ Cung cấp các thiết lập dùng chung cho file như: tự động nạp lại khi file thay đổi (reloadOnChange), file có bắt buộc tồn tại hay không (optional).
			+ Ứng dụng trong mã nguồn: Thư viện này tạo tiền đề cho các thư viện đọc file cụ thể như Microsoft.Extensions.Configuration.Json hoạt động (ví dụ khi gọi .SetBasePath(Directory.GetCurrentDirectory())).
	5. "Microsoft.Extensions.Configuration.Json"
		- Mục đích: là thư viện mở rộng cho hệ thống Configuration của .NET, cho phép ứng dụng đọc dữ liệu cấu hình trực tiếp từ các file định dạng JSON (chẳng hạn như appsettings.json hoặc appsettings.Development.json).
		- Chức năng chính:
			+ Cung cấp phương thức mở rộng .AddJsonFile("appsettings.json") cho ConfigurationBuilder.
			+ Trích xuất các chuỗi kết nối (connection strings), thông số thiết lập ứng dụng từ file JSON thành các key-value pair trong mã C#.
			+ Ứng dụng thực tế: Được sử dụng trực tiếp trong lớp DesignTimeDbContextFactory để đọc chuỗi kết nối database DefaultConnection từ file appsettings.json khi khởi tạo DbContext lúc tạo Migration.

	
	
