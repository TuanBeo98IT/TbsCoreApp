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
                    new Function() { Id = "SYSTEM", Name = "System", ParentId = "", SortOrder = 1, Status = Status.Active, URL = "/", IconCss = "fa-solid fa-desktop" },
                    new Function() { Id = "ROLE", Name = "Group", ParentId = "SYSTEM", SortOrder = 1, Status = Status.Active, URL = "/admin/role/index", IconCss = "fa-solid fa-users-gear" },
                    new Function() { Id = "FUNCTION", Name = "Function", ParentId = "SYSTEM", SortOrder = 2, Status = Status.Active, URL = "/admin/function/index", IconCss = "fa-solid fa-list-check" },
                    new Function() { Id = "USER", Name = "User", ParentId = "SYSTEM", SortOrder = 3, Status = Status.Active, URL = "/admin/user/index", IconCss = "fa-solid fa-user" },
                    new Function() { Id = "ACTIVITY", Name = "Log", ParentId = "SYSTEM", SortOrder = 4, Status = Status.Active, URL = "/admin/activity/index", IconCss = "fa-solid fa-clock-rotate-left" },
                    new Function() { Id = "ERROR", Name = "Error", ParentId = "SYSTEM", SortOrder = 5, Status = Status.Active, URL = "/admin/error/index", IconCss = "fa-solid fa-triangle-exclamation" },
                    new Function() { Id = "SETTING", Name = "Setting", ParentId = "SYSTEM", SortOrder = 6, Status = Status.Active, URL = "/admin/setting/index", IconCss = "fa-solid fa-gear" },

                    // 2. PRODUCT
                    new Function() { Id = "PRODUCT", Name = "Product", ParentId = "", SortOrder = 2, Status = Status.Active, URL = "/", IconCss = "fa-solid fa-box" },
                    new Function() { Id = "PRODUCT_CATEGORY", Name = "Category", ParentId = "PRODUCT", SortOrder = 1, Status = Status.Active, URL = "/admin/productcategory/index", IconCss = "fa-solid fa-layer-group" },
                    new Function() { Id = "PRODUCT_LIST", Name = "Product", ParentId = "PRODUCT", SortOrder = 2, Status = Status.Active, URL = "/admin/product/index", IconCss = "fa-solid fa-boxes-stacked" },
                    new Function() { Id = "BILL", Name = "Bill", ParentId = "PRODUCT", SortOrder = 3, Status = Status.Active, URL = "/admin/bill/index", IconCss = "fa-solid fa-file-invoice-dollar" },

                    // 3. CONTENT
                    new Function() { Id = "CONTENT", Name = "Content", ParentId = "", SortOrder = 3, Status = Status.Active, URL = "/", IconCss = "fa-solid fa-newspaper" },
                    new Function() { Id = "BLOG", Name = "Blog", ParentId = "CONTENT", SortOrder = 1, Status = Status.Active, URL = "/admin/blog/index", IconCss = "fa-solid fa-blog" },

                    // 4. UTILITY
                    new Function() { Id = "UTILITY", Name = "Utility", ParentId = "", SortOrder = 4, Status = Status.Active, URL = "/", IconCss = "fa-solid fa-screwdriver-wrench" },
                    new Function() { Id = "FOOTER", Name = "Footer", ParentId = "UTILITY", SortOrder = 1, Status = Status.Active, URL = "/admin/footer/index", IconCss = "fa-solid fa-shoe-prints" },
                    new Function() { Id = "FEEDBACK", Name = "Feedback", ParentId = "UTILITY", SortOrder = 2, Status = Status.Active, URL = "/admin/feedback/index", IconCss = "fa-solid fa-comment-dots" },
                    new Function() { Id = "ANNOUNCEMENT", Name = "Announcement", ParentId = "UTILITY", SortOrder = 3, Status = Status.Active, URL = "/admin/announcement/index", IconCss = "fa-solid fa-bullhorn" },
                    new Function() { Id = "CONTACT", Name = "Contact", ParentId = "UTILITY", SortOrder = 4, Status = Status.Active, URL = "/admin/contact/index", IconCss = "fa-solid fa-address-book" },
                    new Function() { Id = "SLIDE", Name = "Slide", ParentId = "UTILITY", SortOrder = 5, Status = Status.Active, URL = "/admin/slide/index", IconCss = "fa-solid fa-images" },
                    new Function() { Id = "ADVERTISMENT", Name = "Advertisement", ParentId = "UTILITY", SortOrder = 6, Status = Status.Active, URL = "/admin/advertisment/index", IconCss = "fa-solid fa-rectangle-ad" },

                    // 5. REPORT
                    new Function() { Id = "REPORT", Name = "Report", ParentId = "", SortOrder = 5, Status = Status.Active, URL = "/", IconCss = "fa-solid fa-chart-column" },
                    new Function() { Id = "REVENUES", Name = "Revenue Report", ParentId = "REPORT", SortOrder = 1, Status = Status.Active, URL = "/admin/report/revenues", IconCss = "fa-solid fa-chart-line" },
                    new Function() { Id = "ACCESS", Name = "Access Report", ParentId = "REPORT", SortOrder = 2, Status = Status.Active, URL = "/admin/report/access", IconCss = "fa-solid fa-users-viewfinder" },
                    new Function() { Id = "READER", Name = "Reader Report", ParentId = "REPORT", SortOrder = 3, Status = Status.Active, URL = "/admin/report/reader", IconCss = "fa-solid fa-book-open-reader" }
                });
            }

            // 1. Seed Footer data
            if (_context.Footers.Count(x => x.Id == CommonConstants.DefaultFooterId) == 0)
            {
                string content = "Footer";
                _context.Footers.Add(new Footer()
                {
                    Id = CommonConstants.DefaultFooterId,
                    Content = content
                });
            }

            // 2. Seed Color data
            if (_context.Colors.Count() == 0)
            {
                List<Color> listColor = new List<Color>()
        {
            new Color() { Name = "Black", Code = "#000000" },
            new Color() { Name = "White", Code = "#FFFFFF" },
            new Color() { Name = "Red", Code = "#FF0000" },
            new Color() { Name = "Slate Gray", Code = "#808080" },
            new Color() { Name = "Yellow", Code = "#FFFF00" }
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
                Name = "Home",
                AdvertistmentPositions = new List<AdvertistmentPosition>()
                {
                    new AdvertistmentPosition() { Id = "home-left", Name = "Left", PageId = "home" }
                }
            },
            new AdvertistmentPage()
            {
                Id = "product-cate",
                Name = "Product Category",
                AdvertistmentPositions = new List<AdvertistmentPosition>()
                {
                    new AdvertistmentPosition() { Id = "product-cate-left", Name = "Left", PageId = "product-cate" }
                }
            },
            new AdvertistmentPage()
            {
                Id = "product-detail",
                Name = "Product Detail",
                AdvertistmentPositions = new List<AdvertistmentPosition>()
                {
                    new AdvertistmentPosition() { Id = "product-detail-left", Name = "Left", PageId = "product-detail" }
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
                Description = "Description for Top Slide 1",
                Content = "Content for Top Slide 1",
                Image = "/client-side/images/slider/slide-1.jpg",
                Url = "#",
                DisplayOrder = 1,
                GroupAlias = "top",
                Status = true
            },
            new Slide()
            {
                Name = "Slide 2",
                Description = "Description for Top Slide 2",
                Content = "Content for Top Slide 2",
                Image = "/client-side/images/slider/slide-2.jpg",
                Url = "#",
                DisplayOrder = 2,
                GroupAlias = "top",
                Status = true
            },
            new Slide()
            {
                Name = "Slide 3",
                Description = "Description for Top Slide 3",
                Content = "Content for Top Slide 3",
                Image = "/client-side/images/slider/slide-3.jpg",
                Url = "#",
                DisplayOrder = 3,
                GroupAlias = "top",
                Status = true
            },

            // Brand Sliders
            new Slide() { Name = "Brand 1", Description = "Brand 1", Content = "", Image = "/client-side/images/brand1.png", Url = "#", DisplayOrder = 1, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 2", Description = "Brand 2", Content = "", Image = "/client-side/images/brand2.png", Url = "#", DisplayOrder = 2, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 3", Description = "Brand 3", Content = "", Image = "/client-side/images/brand3.png", Url = "#", DisplayOrder = 3, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 4", Description = "Brand 4", Content = "", Image = "/client-side/images/brand4.png", Url = "#", DisplayOrder = 4, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 5", Description = "Brand 5", Content = "", Image = "/client-side/images/brand5.png", Url = "#", DisplayOrder = 5, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 6", Description = "Brand 6", Content = "", Image = "/client-side/images/brand6.png", Url = "#", DisplayOrder = 6, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 7", Description = "Brand 7", Content = "", Image = "/client-side/images/brand7.png", Url = "#", DisplayOrder = 7, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 8", Description = "Brand 8", Content = "", Image = "/client-side/images/brand8.png", Url = "#", DisplayOrder = 8, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 9", Description = "Brand 9", Content = "", Image = "/client-side/images/brand9.png", Url = "#", DisplayOrder = 9, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 10", Description = "Brand 10", Content = "", Image = "/client-side/images/brand10.png", Url = "#", DisplayOrder = 10, GroupAlias = "brand", Status = true },
            new Slide() { Name = "Brand 11", Description = "Brand 11", Content = "", Image = "/client-side/images/brand11.png", Url = "#", DisplayOrder = 11, GroupAlias = "brand", Status = true }
        };

                _context.Slides.AddRange(slides);
            }

            if (_context.Sizes.Count() == 0)
            {
                List<Size> listSize = new List<Size>()
        {
            new Size() { Name = "XS", Description = "Extra Small", SortOrder = 1 },
            new Size() { Name = "S",  Description = "Small",       SortOrder = 2 },
            new Size() { Name = "M",  Description = "Medium",      SortOrder = 3 },
            new Size() { Name = "L",  Description = "Large",       SortOrder = 4 },
            new Size() { Name = "XL", Description = "Extra Large", SortOrder = 5 },
            new Size() { Name = "XXL", Description = "Double Extra Large", SortOrder = 6 }
        };

                _context.Sizes.AddRange(listSize);
            }

            if (_context.ProductCategories.Count() == 0)
            {
                List<ProductCategory> listProductCategory = new List<ProductCategory>()
        {
            new ProductCategory()
            {
                Name = "Men's Shirts",
                Description = "Description for men's shirts",
                ParentId = null,
                Image = "",
                SortOrder = 1,
                Status = Status.Active,
                SeoPageTitle = "Stylish Men's Shirts",
                SeoAlias = "ao-nam",
                SeoKeywords = "men's shirts, men's fashion, t-shirts, dress shirts",
                SeoDescription = "Providing high-quality and fashionable men's shirts.",
                Products = new List<Product>()
                {
                    new Product() { Name = "Product 1", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 850, OriginalPrice = 800, Description = "Description for Product 1", Content = "<p>Content 1</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "ao-nam", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 1", SeoAlias = "san-pham-1", SeoKeywords = "product 1", SeoDescription = "SEO Description 1" },
                    new Product() { Name = "Product 2", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 900, OriginalPrice = 800, Description = "Description for Product 2", Content = "<p>Content 2</p>", HomeFlag = true, HotFlag = false, ViewCount = 0, Tags = "ao-nam", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 2", SeoAlias = "san-pham-2", SeoKeywords = "product 2", SeoDescription = "SEO Description 2" },
                    new Product() { Name = "Product 3", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 0, OriginalPrice = 800, Description = "Description for Product 3", Content = "<p>Content 3</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "ao-nam", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 3", SeoAlias = "san-pham-3", SeoKeywords = "product 3", SeoDescription = "SEO Description 3" },
                    new Product() { Name = "Product 4", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 0, OriginalPrice = 800, Description = "Description for Product 4", Content = "<p>Content 4</p>", HomeFlag = false, HotFlag = false, ViewCount = 0, Tags = "ao-nam", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 4", SeoAlias = "san-pham-4", SeoKeywords = "product 4", SeoDescription = "SEO Description 4" },
                    new Product() { Name = "Product 5", CategoryID = 1, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 950, OriginalPrice = 800, Description = "Description for Product 5", Content = "<p>Content 5</p>", HomeFlag = false, HotFlag = true, ViewCount = 0, Tags = "ao-nam", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 5", SeoAlias = "san-pham-5", SeoKeywords = "product 5", SeoDescription = "SEO Description 5" },
                }
            },
            new ProductCategory()
            {
                Name = "Women's Tops",
                Description = "Description for women's tops",
                ParentId = null,
                Image = "",
                SortOrder = 2,
                Status = Status.Active,
                SeoPageTitle = "Trendy Women's Tops",
                SeoAlias = "ao-nu",
                SeoKeywords = "women's tops, women's fashion, blouses, t-shirts",
                SeoDescription = "Collection of the hottest women's tops right now.",
                Products = new List<Product>()
                {
                    new Product() { Name = "Product 6", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 800, OriginalPrice = 750, Description = "Description for Product 6", Content = "<p>Content 6</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "ao-nu", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 6", SeoAlias = "san-pham-6", SeoKeywords = "product 6", SeoDescription = "SEO Description 6" },
                    new Product() { Name = "Product 7", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 0, OriginalPrice = 750, Description = "Description for Product 7", Content = "<p>Content 7</p>", HomeFlag = true, HotFlag = false, ViewCount = 0, Tags = "ao-nu", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 7", SeoAlias = "san-pham-7", SeoKeywords = "product 7", SeoDescription = "SEO Description 7" },
                    new Product() { Name = "Product 8", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 850, OriginalPrice = 750, Description = "Description for Product 8", Content = "<p>Content 8</p>", HomeFlag = false, HotFlag = true, ViewCount = 0, Tags = "ao-nu", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 8", SeoAlias = "san-pham-8", SeoKeywords = "product 8", SeoDescription = "SEO Description 8" },
                    new Product() { Name = "Product 9", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 0, OriginalPrice = 750, Description = "Description for Product 9", Content = "<p>Content 9</p>", HomeFlag = false, HotFlag = false, ViewCount = 0, Tags = "ao-nu", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 9", SeoAlias = "san-pham-9", SeoKeywords = "product 9", SeoDescription = "SEO Description 9" },
                    new Product() { Name = "Product 10", CategoryID = 2, Image = "/client-side/images/products/product-1.jpg", Price = 1000, PromotionPrice = 900, OriginalPrice = 750, Description = "Description for Product 10", Content = "<p>Content 10</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "ao-nu", Unit = "Piece", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 10", SeoAlias = "san-pham-10", SeoKeywords = "product 10", SeoDescription = "SEO Description 10" },
                }
            },
            new ProductCategory()
            {
                Name = "Men's Shoes",
                Description = "Description for men's shoes",
                ParentId = null,
                Image = "",
                SortOrder = 3,
                Status = Status.Active,
                SeoPageTitle = "Premium Men's Shoes",
                SeoAlias = "giay-nam",
                SeoKeywords = "men's shoes, sneakers, dress shoes",
                SeoDescription = "Selection of stylish men's sneakers and formal shoes.",
                Products = new List<Product>()
                {
                    new Product() { Name = "Product 11", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 1000, OriginalPrice = 900, Description = "Description for Product 11", Content = "<p>Content 11</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "giay-nam", Unit = "Pair", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 11", SeoAlias = "san-pham-11", SeoKeywords = "product 11", SeoDescription = "SEO Description 11" },
                    new Product() { Name = "Product 12", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 0, OriginalPrice = 900, Description = "Description for Product 12", Content = "<p>Content 12</p>", HomeFlag = true, HotFlag = false, ViewCount = 0, Tags = "giay-nam", Unit = "Pair", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 12", SeoAlias = "san-pham-12", SeoKeywords = "product 12", SeoDescription = "SEO Description 12" },
                    new Product() { Name = "Product 13", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 1100, OriginalPrice = 900, Description = "Description for Product 13", Content = "<p>Content 13</p>", HomeFlag = false, HotFlag = true, ViewCount = 0, Tags = "giay-nam", Unit = "Pair", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 13", SeoAlias = "san-pham-13", SeoKeywords = "product 13", SeoDescription = "SEO Description 13" },
                    new Product() { Name = "Product 14", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 0, OriginalPrice = 900, Description = "Description for Product 14", Content = "<p>Content 14</p>", HomeFlag = false, HotFlag = false, ViewCount = 0, Tags = "giay-nam", Unit = "Pair", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 14", SeoAlias = "san-pham-14", SeoKeywords = "product 14", SeoDescription = "SEO Description 14" },
                    new Product() { Name = "Product 15", CategoryID = 3, Image = "/client-side/images/products/product-1.jpg", Price = 1200, PromotionPrice = 1050, OriginalPrice = 900, Description = "Description for Product 15", Content = "<p>Content 15</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "giay-nam", Unit = "Pair", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 15", SeoAlias = "san-pham-15", SeoKeywords = "product 15", SeoDescription = "SEO Description 15" },
                }
            },
            new ProductCategory()
            {
                Name = "Women's Shoes",
                Description = "Description for women's shoes",
                ParentId = null,
                Image = "",
                SortOrder = 4,
                Status = Status.Active,
                SeoPageTitle = "Fashionable Women's Shoes",
                SeoAlias = "giay-nu",
                SeoKeywords = "women's shoes, high heels, women's sneakers",
                SeoDescription = "Providing comfortable and stylish footwear for women.",
                Products = new List<Product>()
                {
                    new Product() { Name = "Product 16", CategoryID = 4, Image = "/client-side/images/products/product-1.jpg", Price = 1100, PromotionPrice = 950, OriginalPrice = 850, Description = "Description for Product 16", Content = "<p>Content 16</p>", HomeFlag = true, HotFlag = true, ViewCount = 0, Tags = "giay-nu", Unit = "Pair", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 16", SeoAlias = "san-pham-16", SeoKeywords = "product 16", SeoDescription = "SEO Description 16" },
                    new Product() { Name = "Product 17", CategoryID = 4, Image = "/client-side/images/products/product-1.jpg", Price = 1100, PromotionPrice = 0, OriginalPrice = 850, Description = "Description for Product 17", Content = "<p>Content 17</p>", HomeFlag = true, HotFlag = false, ViewCount = 0, Tags = "giay-nu", Unit = "Pair", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 17", SeoAlias = "san-pham-17", SeoKeywords = "product 17", SeoDescription = "SEO Description 17" },
                    new Product() { Name = "Product 18", CategoryID = 4, Image = "/client-side/images/products/product-1.jpg", Price = 1100, PromotionPrice = 1000, OriginalPrice = 850, Description = "Description for Product 18", Content = "<p>Content 18</p>", HomeFlag = false, HotFlag = true, ViewCount = 0, Tags = "giay-nu", Unit = "Pair", Status = Status.Active, DateCreated = DateTime.Now, DateModified = DateTime.Now, SeoPageTitle = "Product 18", SeoAlias = "san-pham-18", SeoKeywords = "product 18", SeoDescription = "SEO Description 18" }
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
                    Name = "Homepage Title",
                    Value1 = "TeduShop Homepage",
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
                    Name = "Homepage Keywords",
                    Value1 = "TeduShop Homepage, men's fashion, women's fashion",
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
                    Name = "Homepage Description",
                    Value1 = "TeduShop Homepage - Trusted retail store for men's and women's fashion",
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
                    Name = "Homepage Hotline",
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
                    Name = "Contact Email",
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
                    Name = "Contact Address",
                    Value1 = "Hanoi, Vietnam",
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
            // Call once at the end to save all changes from blocks 3 -> 8 to the DB
            */
            _context.SaveChanges();
        }
    }
}