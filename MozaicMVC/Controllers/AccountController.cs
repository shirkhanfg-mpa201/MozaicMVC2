using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MozaicMVC.Models;
using MozaicMVC.ViewModels;
using System.Threading.Tasks;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;


namespace MozaicMVC.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, RoleManager<IdentityRole> _roleManager) : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid) {
                return View(vm);
            }

            var user = await _userManager.FindByEmailAsync(vm.Email);

            if (user is null) {

                ModelState.AddModelError("","Error or model ");
                return View(vm);
            };

            var signInResult = await _signInManager.CheckPasswordSignInAsync(user,vm.Password,false);

            if (!signInResult.Succeeded) {
                ModelState.AddModelError("", "Error or Model");
                return View(vm);
            
            }

            return RedirectToAction("Index","Home");

           
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid) {
                return View(vm);
            }

            AppUser user = new AppUser()
            {
                FullName =vm.FullName,
                UserName =vm.UserName,
                Email= vm.Email

            };


            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded) {

                foreach (var error in result.Errors) {

                    ModelState.AddModelError("",error.Description);
                }
                return View(vm);
            }

            await _userManager.AddToRoleAsync(user,"Member");
            await _signInManager.SignInAsync(user,false);
            return RedirectToAction("Login","Account");
        }


        public async Task<IActionResult> CreateRoles()
        {
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Admin" });
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Member" });
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Moderator" });

            return Ok("Roled created");
        }
    }
}
