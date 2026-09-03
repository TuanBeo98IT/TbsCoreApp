using Microsoft.AspNetCore.Mvc;
using TbsCoreApp.Extensions;

namespace TbsCoreApp.Areas.Admin.Controllers
{
    public class HomeController : BaseController
    {
        public IActionResult Index()
        {
            var email = User.GetSpecificClaim("Email");
            return View();
        }
    }
}
