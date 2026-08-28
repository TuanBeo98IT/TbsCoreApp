using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using TbsCoreApp.Data.Entities;
using TbsCoreApp.Data.Enums;
using TbsCoreApp.Utilities.Constants;

namespace TbsCoreApp.Data.EF
{
    public class DbInitializer
    {
        private readonly AppDbContext _context;
        private UserManager<AppUser> _userManager;
        private RoleManager<AppRole> _roleManager;

        public DbInitializer(AppDbContext context, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task Seed()
        {
            // 1. Seed Roles
            if (!_roleManager.Roles.Any())
            {
                await _roleManager.CreateAsync(new AppRole()
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    Description = "Top manager"
                });

                await _roleManager.CreateAsync(new AppRole()
                {
                    Name = "Staff",
                    NormalizedName = "STAFF",
                    Description = "Staff"
                });

                await _roleManager.CreateAsync(new AppRole()
                {
                    Name = "Customer",
                    NormalizedName = "CUSTOMER",
                    Description = "Customer"
                });
            }

            // 2. Seed Users            
            if (!_userManager.Users.Any())
            {
                await _userManager.CreateAsync(new AppUser()
                {
                    UserName = "admin",
                    FullName = "Administrator",
                    Email = "admin@gmail.com",
                    Balance = 0,
                    Avatar = string.Empty,
                    DateCreated = DateTime.Now,
                    DateModified = DateTime.Now,
                    Status = Status.Active
                }, "123654$");

                var user = await _userManager.FindByNameAsync("admin");
                await _userManager.AddToRoleAsync(user, "Admin");
            }

            if (_context.Functions.Count() == 0)
            {
                _context.Functions.AddRange(new List<Function>()
                {
                    // 1. SYSTEM
                    new Function() { Id = "SYSTEM", Name = "Hệ thống", ParentId = "", SortOrder = 1, Status = Status.Active, URL = "/", IconCss = "fa-desktop" },
                    new Function() { Id = "ROLE", Name = "Nhóm", ParentId = "SYSTEM", SortOrder = 1, Status = Status.Active, URL = "/admin/role/index", IconCss = "fa-home" },
                    new Function() { Id = "FUNCTION", Name = "Chức năng", ParentId = "SYSTEM", SortOrder = 2, Status = Status.Active, URL = "/admin/function/index", IconCss = "fa-home" },
                    new Function() { Id = "USER", Name = "Người dùng", ParentId = "SYSTEM", SortOrder = 3, Status = Status.Active, URL = "/admin/user/index", IconCss = "fa-home" },
                    new Function() { Id = "ACTIVITY", Name = "Nhật ký", ParentId = "SYSTEM", SortOrder = 4, Status = Status.Active, URL = "/admin/activity/index", IconCss = "fa-home" },
                    new Function() { Id = "ERROR", Name = "Lỗi", ParentId = "SYSTEM", SortOrder = 5, Status = Status.Active, URL = "/admin/error/index", IconCss = "fa-home" },
                    new Function() { Id = "SETTING", Name = "Cấu hình", ParentId = "SYSTEM", SortOrder = 6, Status = Status.Active, URL = "/admin/setting/index", IconCss = "fa-home" },

                    // 2. PRODUCT
                    new Function() { Id = "PRODUCT", Name = "Sản phẩm", ParentId = "", SortOrder = 2, Status = Status.Active, URL = "/", IconCss = "fa-chevron-down" },
                    new Function() { Id = "PRODUCT_CATEGORY", Name = "Danh mục", ParentId = "PRODUCT", SortOrder = 1, Status = Status.Active, URL = "/admin/productcategory/index", IconCss = "fa-chevron-down" },
                    new Function() { Id = "PRODUCT_LIST", Name = "Sản phẩm", ParentId = "PRODUCT", SortOrder = 2, Status = Status.Active, URL = "/admin/product/index", IconCss = "fa-chevron-down" },
                    new Function() { Id = "BILL", Name = "Hóa đơn", ParentId = "PRODUCT", SortOrder = 3, Status = Status.Active, URL = "/admin/bill/index", IconCss = "fa-chevron-down" },

                    // 3. CONTENT
                    new Function() { Id = "CONTENT", Name = "Nội dung", ParentId = "", SortOrder = 3, Status = Status.Active, URL = "/", IconCss = "fa-table" },
                    new Function() { Id = "BLOG", Name = "Bài viết", ParentId = "CONTENT", SortOrder = 1, Status = Status.Active, URL = "/admin/blog/index", IconCss = "fa-table" },

                    // 4. UTILITY
                    new Function() { Id = "UTILITY", Name = "Tiện ích", ParentId = "", SortOrder = 4, Status = Status.Active, URL = "/", IconCss = "fa-clone" },
                    new Function() { Id = "FOOTER", Name = "Footer", ParentId = "UTILITY", SortOrder = 1, Status = Status.Active, URL = "/admin/footer/index", IconCss = "fa-clone" },
                    new Function() { Id = "FEEDBACK", Name = "Phản hồi", ParentId = "UTILITY", SortOrder = 2, Status = Status.Active, URL = "/admin/feedback/index", IconCss = "fa-clone" },
                    new Function() { Id = "ANNOUNCEMENT", Name = "Thông báo", ParentId = "UTILITY", SortOrder = 3, Status = Status.Active, URL = "/admin/announcement/index", IconCss = "fa-clone" },
                    new Function() { Id = "CONTACT", Name = "Liên hệ", ParentId = "UTILITY", SortOrder = 4, Status = Status.Active, URL = "/admin/contact/index", IconCss = "fa-clone" },
                    new Function() { Id = "SLIDE", Name = "Slide", ParentId = "UTILITY", SortOrder = 5, Status = Status.Active, URL = "/admin/slide/index", IconCss = "fa-clone" },
                    new Function() { Id = "ADVERTISMENT", Name = "Quảng cáo", ParentId = "UTILITY", SortOrder = 6, Status = Status.Active, URL = "/admin/advertisment/index", IconCss = "fa-clone" },

                    // 5. REPORT
                    new Function() { Id = "REPORT", Name = "Báo cáo", ParentId = "", SortOrder = 5, Status = Status.Active, URL = "/", IconCss = "fa-bar-chart-o" },
                    new Function() { Id = "REVENUES", Name = "Báo cáo doanh thu", ParentId = "REPORT", SortOrder = 1, Status = Status.Active, URL = "/admin/report/revenues", IconCss = "fa-bar-chart-o" },
                    new Function() { Id = "ACCESS", Name = "Báo cáo truy cập", ParentId = "REPORT", SortOrder = 2, Status = Status.Active, URL = "/admin/report/access", IconCss = "fa-bar-chart-o" },
                    new Function() { Id = "READER", Name = "Báo cáo độc giả", ParentId = "REPORT", SortOrder = 3, Status = Status.Active, URL = "/admin/report/reader", IconCss = "fa-bar-chart-o" }
                });

            }

            // 1. Seed dữ liệu cho Footers
            if (_context.Footers.Count(x => x.Id == CommonConstants.DefaultFooterId) == 0)
            {
                string content = "Footer";
                _context.Footers.Add(new Footer()
                {
                    Id = CommonConstants.DefaultFooterId,
                    Content = content
                });
            }

            // 2. Seed dữ liệu cho Colors
            if (_context.Colors.Count() == 0)
            {
                List<Color> listColor = new List<Color>()
                {
                    new Color() { Name = "Đen", Code = "#000000" },
                    new Color() { Name = "Trắng", Code = "#FFFFFF" },
                    new Color() { Name = "Đỏ", Code = "#FF0000" },
                    new Color() { Name = "Xanh xám", Code = "#808080" },
                    new Color() { Name = "Vàng", Code = "#FFFF00" }
                };
                _context.Colors.AddRange(listColor);
            }

            if (_context.AdvertistmentPages.Count() == 0)
            {
                List<AdvertistmentPage> pages = new List<AdvertistmentPage>()
                {
                    new AdvertistmentPage()
                    {
                        Id = "home",
                        Name = "Trang chủ",
                        AdvertistmentPositions = new List<AdvertistmentPosition>()
                        {
                            new AdvertistmentPosition() { Id = "home-left", Name = "Bên trái", PageId = "home" }
                        }
                    },
                    new AdvertistmentPage()
                    {
                        Id = "product-cate",
                        Name = "Danh mục sản phẩm",
                        AdvertistmentPositions = new List<AdvertistmentPosition>()
                        {
                            new AdvertistmentPosition() { Id = "product-cate-left", Name = "Bên trái", PageId = "product-cate" }
                        }
                    },
                    new AdvertistmentPage()
                    {
                        Id = "product-detail",
                        Name = "Chi tiết sản phẩm",
                        AdvertistmentPositions = new List<AdvertistmentPosition>()
                        {
                            new AdvertistmentPosition() { Id = "product-detail-left", Name = "Bên trái", PageId = "product-detail" }
                        }
                    }
                };

                _context.AdvertistmentPages.AddRange(pages);
            }

            if (_context.Slides.Count() == 0)
            {
                List<Slide> slides = new List<Slide>()
                {
                    // Top Sliders
                    new Slide()
                    {
                        Name = "Slide 1",
                        Description = "Mô tả cho Top Slide 1",
                        Content = "Nội dung cho Top Slide 1",
                        Image = "/client-side/images/slider/slide-1.jpg",
                        Url = "#",
                        DisplayOrder = 1,
                        GroupAlias = "top",
                        Status = true
                    },
                    new Slide()
                    {
                        Name = "Slide 2",
                        Description = "Mô tả cho Top Slide 2",
                        Content = "Nội dung cho Top Slide 2",
                        Image = "/client-side/images/slider/slide-2.jpg",
                        Url = "#",
                        DisplayOrder = 2,
                        GroupAlias = "top",
                        Status = true
                    },
                    new Slide()
                    {
                        Name = "Slide 3",
                        Description = "Mô tả cho Top Slide 3",
                        Content = "Nội dung cho Top Slide 3",
                        Image = "/client-side/images/slider/slide-3.jpg",
                        Url = "#",
                        DisplayOrder = 3,
                        GroupAlias = "top",
                        Status = true
                    },

                    // Brand Sliders
                    new Slide() { Name = "Brand 1", Description = "Thương hiệu 1", Content = "", Image = "/client-side/images/brand1.png", Url = "#", DisplayOrder = 1, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 2", Description = "Thương hiệu 2", Content = "", Image = "/client-side/images/brand2.png", Url = "#", DisplayOrder = 2, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 3", Description = "Thương hiệu 3", Content = "", Image = "/client-side/images/brand3.png", Url = "#", DisplayOrder = 3, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 4", Description = "Thương hiệu 4", Content = "", Image = "/client-side/images/brand4.png", Url = "#", DisplayOrder = 4, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 5", Description = "Thương hiệu 5", Content = "", Image = "/client-side/images/brand5.png", Url = "#", DisplayOrder = 5, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 6", Description = "Thương hiệu 6", Content = "", Image = "/client-side/images/brand6.png", Url = "#", DisplayOrder = 6, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 7", Description = "Thương hiệu 7", Content = "", Image = "/client-side/images/brand7.png", Url = "#", DisplayOrder = 7, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 8", Description = "Thương hiệu 8", Content = "", Image = "/client-side/images/brand8.png", Url = "#", DisplayOrder = 8, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 9", Description = "Thương hiệu 9", Content = "", Image = "/client-side/images/brand9.png", Url = "#", DisplayOrder = 9, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 10", Description = "Thương hiệu 10", Content = "", Image = "/client-side/images/brand10.png", Url = "#", DisplayOrder = 10, GroupAlias = "brand", Status = true },
                    new Slide() { Name = "Brand 11", Description = "Thương hiệu 11", Content = "", Image = "/client-side/images/brand11.png", Url = "#", DisplayOrder = 11, GroupAlias = "brand", Status = true }
                };

                _context.Slides.AddRange(slides);
            }

            if (_context.Sizes.Count() == 0)
            {
                List<Size> listSize = new List<Size>()
                {
                    new Size() { Name = "XS", Description = "Size Kích thước rất nhỏ", SortOrder = 1 },
                    new Size() { Name = "S",  Description = "Size Kích thước nhỏ",     SortOrder = 2 },
                    new Size() { Name = "M",  Description = "Size Kích thước vừa",     SortOrder = 3 },
                    new Size() { Name = "L",  Description = "Size Kích thước lớn",     SortOrder = 4 },
                    new Size() { Name = "XL", Description = "Size Kích thước rất lớn", SortOrder = 5 },
                    new Size() { Name = "XXL", Description = "Size Kích thước đặc biệt lớn", SortOrder = 6 }
                };

                _context.Sizes.AddRange(listSize);
            }

            if (_context.ProductCategories.Count() == 0)
            {
                List<ProductCategory> listProductCategory = new List<ProductCategory>()
                {
                    new ProductCategory()
                    {
                        Name = "Áo nam",
                        Description = "Mô tả cho áo nam",
                        ParentId = null,
                        Image = "",
                        SortOrder = 1,
                        Status = Status.Active,
                        SeoPageTitle = "Áo Nam Cực Đẹp",
                        SeoAlias = "ao-nam",
                        SeoKeywords = "ao nam, thoi trang nam, ao thun nam, ao somi nam",
                        SeoDescription = "Chuyên cung cấp các sản phẩm áo nam thời trang, chất lượng cao.",
                        Products = new List<Product>()
                        {
                            new Product() { Name = "Sản phẩm 1", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 850, OriginalPrice = 800, Description = "Mô tả SP 1", Content = "<p>Nội dung 1</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "ao-nam", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 1", SeoAlias = "san-pham-1", SeoKeywords = "san pham 1", SeoDescription = "Mô tả SEO 1" },
                            new Product() { Name = "Sản phẩm 2", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 900, OriginalPrice = 800, Description = "Mô tả SP 2", Content = "<p>Nội dung 2</p>", HomeFlag = true, HotFlag = false, ViewCount = 0, Tags = "ao-nam", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 2", SeoAlias = "san-pham-2", SeoKeywords = "san pham 2", SeoDescription = "Mô tả SEO 2" },
                            new Product() { Name = "Sản phẩm 3", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 0, OriginalPrice = 800, Description = "Mô tả SP 3", Content = "<p>Nội dung 3</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "ao-nam", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 3", SeoAlias = "san-pham-3", SeoKeywords = "san pham 3", SeoDescription = "Mô tả SEO 3" },
                            new Product() { Name = "Sản phẩm 4", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 0, OriginalPrice = 800, Description = "Mô tả SP 4", Content = "<p>Nội dung 4</p>", HomeFlag = false, HotFlag = false, ViewCount = 0, Tags = "ao-nam", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 4", SeoAlias = "san-pham-4", SeoKeywords = "san pham 4", SeoDescription = "Mô tả SEO 4" },
                            new Product() { Name = "Sản phẩm 5", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 950, OriginalPrice = 800, Description = "Mô tả SP 5", Content = "<p>Nội dung 5</p>", HomeFlag = false, HotFlag = true, ViewCount = 0, Tags = "ao-nam", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 5", SeoAlias = "san-pham-5", SeoKeywords = "san pham 5", SeoDescription = "Mô tả SEO 5" },
                        }
                    },
                    new ProductCategory()
                    {
                        Name = "Áo nữ",
                        Description = "Mô tả cho áo nữ",
                        ParentId = null,
                        Image = "",
                        SortOrder = 2,
                        Status = Status.Active,
                        SeoPageTitle = "Áo Nữ Thời Trang",
                        SeoAlias = "ao-nu",
                        SeoKeywords = "ao nu, thoi trang nu, ao kieu nu, ao thun nu",
                        SeoDescription = "Bộ sưu tập các mẫu áo nữ hot nhất hiện nay.",
                        Products = new List<Product>()
                        {
                            new Product() { Name = "Sản phẩm 6", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 800, OriginalPrice = 750, Description = "Mô tả SP 6", Content = "<p>Nội dung 6</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "ao-nu", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 6", SeoAlias = "san-pham-6", SeoKeywords = "san pham 6", SeoDescription = "Mô tả SEO 6" },
                            new Product() { Name = "Sản phẩm 7", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 0, OriginalPrice = 750, Description = "Mô tả SP 7", Content = "<p>Nội dung 7</p>", HomeFlag = true, HotFlag = false, ViewCount = 0, Tags = "ao-nu", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 7", SeoAlias = "san-pham-7", SeoKeywords = "san pham 7", SeoDescription = "Mô tả SEO 7" },
                            new Product() { Name = "Sản phẩm 8", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 850, OriginalPrice = 750, Description = "Mô tả SP 8", Content = "<p>Nội dung 8</p>", HomeFlag = false, HotFlag = true, ViewCount = 0, Tags = "ao-nu", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 8", SeoAlias = "san-pham-8", SeoKeywords = "san pham 8", SeoDescription = "Mô tả SEO 8" },
                            new Product() { Name = "Sản phẩm 9", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 0, OriginalPrice = 750, Description = "Mô tả SP 9", Content = "<p>Nội dung 9</p>", HomeFlag = false, HotFlag = false, ViewCount = 0, Tags = "ao-nu", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 9", SeoAlias = "san-pham-9", SeoKeywords = "san pham 9", SeoDescription = "Mô tả SEO 9" },
                            new Product() { Name = "Sản phẩm 10", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 900, OriginalPrice = 750, Description = "Mô tả SP 10", Content = "<p>Nội dung 10</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "ao-nu", Unit = "Cái", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 10", SeoAlias = "san-pham-10", SeoKeywords = "san pham 10", SeoDescription = "Mô tả SEO 10" },
                        }
                    },
                    new ProductCategory()
                    {
                        Name = "Giày nam",
                        Description = "Mô tả giày nam",
                        ParentId = null,
                        Image = "",
                        SortOrder = 3,
                        Status = Status.Active,
                        SeoPageTitle = "Giày Nam Cao Cấp",
                        SeoAlias = "giay-nam",
                        SeoKeywords = "giay nam, giay the thao nam, giay da nam",
                        SeoDescription = "Tổng hợp các mẫu giày nam đẹp, thể thao, công sở.",
                        Products = new List<Product>()
                        {
                            new Product() { Name = "Sản phẩm 11", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 1000, OriginalPrice = 900, Description = "Mô tả SP 11", Content = "<p>Nội dung 11</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "giay-nam", Unit = "Đôi", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 11", SeoAlias = "san-pham-11", SeoKeywords = "san pham 11", SeoDescription = "Mô tả SEO 11" },
                            new Product() { Name = "Sản phẩm 12", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 0, OriginalPrice = 900, Description = "Mô tả SP 12", Content = "<p>Nội dung 12</p>", HomeFlag = true, HotFlag = false, ViewCount = 0, Tags = "giay-nam", Unit = "Đôi", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 12", SeoAlias = "san-pham-12", SeoKeywords = "san pham 12", SeoDescription = "Mô tả SEO 12" },
                            new Product() { Name = "Sản phẩm 13", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 1100, OriginalPrice = 900, Description = "Mô tả SP 13", Content = "<p>Nội dung 13</p>", HomeFlag = false, HotFlag = true, ViewCount = 0, Tags = "giay-nam", Unit = "Đôi", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 13", SeoAlias = "san-pham-13", SeoKeywords = "san pham 13", SeoDescription = "Mô tả SEO 13" },
                            new Product() { Name = "Sản phẩm 14", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 0, OriginalPrice = 900, Description = "Mô tả SP 14", Content = "<p>Nội dung 14</p>", HomeFlag = false, HotFlag = false, ViewCount = 0, Tags = "giay-nam", Unit = "Đôi", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 14", SeoAlias = "san-pham-14", SeoKeywords = "san pham 14", SeoDescription = "Mô tả SEO 14" },
                            new Product() { Name = "Sản phẩm 15", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 1050, OriginalPrice = 900, Description = "Mô tả SP 15", Content = "<p>Nội dung 15</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "giay-nam", Unit = "Đôi", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 15", SeoAlias = "san-pham-15", SeoKeywords = "san pham 15", SeoDescription = "Mô tả SEO 15" },
                        }
                    },
                    new ProductCategory()
                    {
                        Name = "Giày nữ",
                        Description = "Mô tả giày nữ",
                        ParentId = null,
                        Image = "",
                        SortOrder = 4,
                        Status = Status.Active,
                        SeoPageTitle = "Giày Nữ Thời Trang",
                        SeoAlias = "giay-nu",
                        SeoKeywords = "giay nu, giay cao got, giay the thao nu",
                        SeoDescription = "Cung cấp các mẫu giày nữ thời trang, cá tính và êm chân.",
                        Products = new List<Product>()
                        {
                            new Product() { Name = "Sản phẩm 16", CategoryID = 4, Image = "/client-side/images/products/product-1.jpg", Price = 1100, PromotionPrice = 950, OriginalPrice = 850, Description = "Mô tả SP 16", Content = "<p>Nội dung 16</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "giay-nu", Unit = "Đôi", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 16", SeoAlias = "san-pham-16", SeoKeywords = "san pham 16", SeoDescription = "Mô tả SEO 16" },
                            new Product() { Name = "Sản phẩm 17", CategoryID = 4, Image = "/client-side/images/products/product-1.jpg", Price = 1100, PromotionPrice = 0, OriginalPrice = 850, Description = "Mô tả SP 17", Content = "<p>Nội dung 17</p>", HomeFlag = true, HotFlag = false, ViewCount = 0, Tags = "giay-nu", Unit = "Đôi", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 17", SeoAlias = "san-pham-17", SeoKeywords = "san pham 17", SeoDescription = "Mô tả SEO 17" },
                            new Product() { Name = "Sản phẩm 18", CategoryID = 4, Image = "/client-side/images/products/product-1.jpg", Price = 1100, PromotionPrice = 1000, OriginalPrice = 850, Description = "Mô tả SP 18", Content = "<p>Nội dung 18</p>", HomeFlag = false, HotFlag = true, ViewCount = 0, Tags = "giay-nu", Unit = "Đôi", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Sản phẩm 18", SeoAlias = "san-pham-18", SeoKeywords = "san pham 18", SeoDescription = "Mô tả SEO 18" }
                        }
                    }
                };

                _context.ProductCategories.AddRange(listProductCategory);
            }

            if (!_context.SystemConfigs.Any(x => x.Id == "HomeTitle"))
            {
                _context.SystemConfigs.Add(new SystemConfig()
                {
                    Id = "HomeTitle",
                    Name = "Tiêu đề trang chủ",
                    Value1 = "Trang chủ TeduShop",
                    Value2 = "",
                    Value3 = "",
                    Value4 = "",
                    Value5 = "",
                    Status = Status.Active
                });
            }

            if (!_context.SystemConfigs.Any(x => x.Id == "HomeMetaKeyword"))
            {
                _context.SystemConfigs.Add(new SystemConfig()
                {
                    Id = "HomeMetaKeyword",
                    Name = "Từ khoá trang chủ",
                    Value1 = "Trang chủ TeduShop, thời trang nam, thời trang nữ",
                    Value2 = "",
                    Value3 = "",
                    Value4 = "",
                    Value5 = "",
                    Status = Status.Active
                });
            }

            if (!_context.SystemConfigs.Any(x => x.Id == "HomeMetaDescription"))
            {
                _context.SystemConfigs.Add(new SystemConfig()
                {
                    Id = "HomeMetaDescription",
                    Name = "Mô tả trang chủ",
                    Value1 = "Trang chủ TeduShop - Cửa hàng bán lẻ thời trang nam nữ uy tín",
                    Value2 = "",
                    Value3 = "",
                    Value4 = "",
                    Value5 = "",
                    Status = Status.Active
                });
            }

            if (!_context.SystemConfigs.Any(x => x.Id == "HomeHotline"))
            {
                _context.SystemConfigs.Add(new SystemConfig()
                {
                    Id = "HomeHotline",
                    Name = "Hotline trang chủ",
                    Value1 = "0900000000",
                    Value2 = "",
                    Value3 = "",
                    Value4 = "",
                    Value5 = "",
                    Status = Status.Active
                });
            }

            if (!_context.SystemConfigs.Any(x => x.Id == "HomeEmail"))
            {
                _context.SystemConfigs.Add(new SystemConfig()
                {
                    Id = "HomeEmail",
                    Name = "Email liên hệ",
                    Value1 = "contact@tedushop.com",
                    Value2 = "",
                    Value3 = "",
                    Value4 = "",
                    Value5 = "",
                    Status = Status.Active
                });
            }

            if (!_context.SystemConfigs.Any(x => x.Id == "HomeAddress"))
            {
                _context.SystemConfigs.Add(new SystemConfig()
                {
                    Id = "HomeAddress",
                    Name = "Địa chỉ liên hệ",
                    Value1 = "Hà Nội, Việt Nam",
                    Value2 = "",
                    Value3 = "",
                    Value4 = "",
                    Value5 = "",
                    Status = Status.Active
                });
            }

            if (!_context.SystemConfigs.Any(x => x.Id == "HomeFacebook"))
            {
                _context.SystemConfigs.Add(new SystemConfig()
                {
                    Id = "HomeFacebook",
                    Name = "Facebook Page",
                    Value1 = "https://facebook.com/tedushop",
                    Value2 = "",
                    Value3 = "",
                    Value4 = "",
                    Value5 = "",
                    Status = Status.Active
                });
            }

            /*
            // Gọi duy nhất 1 lần ở cuối để lưu toàn bộ các thay đổi từ mảng 3 -> 8 vào DB
            */
            _context.SaveChanges();
        }
    }
}