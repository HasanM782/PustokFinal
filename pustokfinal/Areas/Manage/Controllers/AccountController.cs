using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebAppPustok.Areas.Manage.ViewModels;
using WebAppPustok.Models;

namespace WebAppPustok.Areas.Manage.Controllers
{
    [Area("Manage")]
    public class AccountController
        (UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RoleManager<IdentityRole> roleManager)
        : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(AdminLoginVm adminLoginVm, string ReturnUrl)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Username or Password is incorrect");
                return View();
            }
            var user = await userManager.FindByNameAsync(adminLoginVm.Username);
            if (user == null)
            {
                ModelState.AddModelError("", "Username or Password is incorrect");
                return View();
            }
            if (await userManager.IsInRoleAsync(user, "Member"))
            {
                ModelState.AddModelError("", "Username or Password is incorrect");
                return View();
            }
            var result = await userManager.CheckPasswordAsync(user, adminLoginVm.Password);
            if (!result)
            {
                ModelState.AddModelError("", "Username or Password is incorrect");
                return View();
            }
            await signInManager.SignInAsync(user, false);
            return RedirectToAction("index", "dashboard");
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("login");
        }

        public async Task<IActionResult> CreateAdmin()
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("Member"))
                await roleManager.CreateAsync(new IdentityRole("Member"));

            var existingUser = await userManager.FindByNameAsync("_Admin");
            if (existingUser != null)
            {
                await userManager.AddToRoleAsync(existingUser, "Admin");
                return Json("Role added to existing admin");
            }

            AppUser appUser = new AppUser
            {
                FullName = "Admin",
                UserName = "_Admin",
                Email = "admin@gmail.com",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(appUser, "_Admin123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(appUser, "Admin");

            return Json(result);
        }
    }
}