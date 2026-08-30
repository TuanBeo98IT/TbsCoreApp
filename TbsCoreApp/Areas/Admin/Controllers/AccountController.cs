using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TbsCoreApp.Data.Entities;

namespace TbsCoreApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            // Nếu LoginController thuộc Area Admin:
            return RedirectToAction("Index", "Login", new { area = "Admin" });

            // NẾU LoginController nằm ngoài Area Admin (Root), hãy đổi thành:
            // return RedirectToAction("Index", "Login", new { area = "" });
        }
    }
}