using FinalProjectMvc.Models;
using FinalProjectMvc.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectMvc.Controllers
{
    public class MyAccountController : Controller
    {

        private readonly IAccountService _accountService;
        private readonly UserManager<AppUser> _userManager;
        public MyAccountController(IAccountService accountService, UserManager<AppUser> userManager)
        {
            _accountService = accountService;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmail(string newEmail)
        {
            var user = _userManager.GetUserId(User);
            var mail = await _accountService.EditEmailAsync(user, newEmail);
            return Json(new { message = mail });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUsername(string newUsername)
        {
            var user = _userManager.GetUserId(User);
            var username = await _accountService.EditUsernameAsync(user, newUsername);
            return Json(new { message = username });
        }
    }
}
