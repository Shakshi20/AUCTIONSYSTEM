//using AUCTIONSYSTEM.Models;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using System.Threading.Tasks;

//namespace AUCTIONSYSTEM.Controllers
//{
//    public class AccountController : Controller
//    {
//        private readonly UserManager<ApplicationUser> _userManager;
//        private readonly SignInManager<ApplicationUser> _signInManager;

//        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
//        {
//            _userManager = userManager;
//            _signInManager = signInManager;
//        }

//        // ========== REGISTER ==========
//        [HttpGet]
//        public IActionResult Register() => View();

//        [HttpPost]
//        [AllowAnonymous]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Register(RegisterViewModel model, string returnUrl = null)
//        {
//            if (ModelState.IsValid)
//            {
//                var user = new ApplicationUser
//                {
//                    UserName = model.Email,
//                    Email = model.Email,
//                    FullName = model.FullName
//                };

//                var result = await _userManager.CreateAsync(user, model.Password);

//                if (result.Succeeded)
//                {
//                    TempData["SuccessMessage"] = "Registration successful! Please login.";
//                    return RedirectToAction(nameof(Login));
//                }

//                foreach (var error in result.Errors)
//                    ModelState.AddModelError("", error.Description);
//            }

//            return View(model);
//        }

//        // ========== LOGIN GET ==========
//        [HttpGet]
//        public IActionResult Login(string returnUrl = null)
//        {
//            ViewData["ReturnUrl"] = returnUrl;
//            return View();
//        }

//        // ========== LOGIN POST (FIXED) ==========
//        [HttpPost]
//        [AllowAnonymous]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
//        {
//            if (!ModelState.IsValid)
//                return View(model);

//            var result = await _signInManager.PasswordSignInAsync(
//                model.Email,
//                model.Password,
//                model.RememberMe,
//                lockoutOnFailure: false);

//            if (result.Succeeded)
//            {
//                // 1. Check if a local return URL was provided (e.g., user tried to access Dashboard before logging in)
//                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//                    return Redirect(returnUrl);

//                // 2. If no return URL, redirect to the Dashboard instead of the Auction Index
//                return RedirectToAction("Dashboard", "Auction"); // <-- FIX APPLIED HERE
//            }

//            if (result.IsLockedOut)
//                return RedirectToAction(nameof(Lockout));

//            ModelState.AddModelError("", "Invalid login attempt.");
//            return View(model);
//        }

//        // ========== LOGOUT ==========
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Logout()
//        {
//            await _signInManager.SignOutAsync();
//            return RedirectToAction("Index", "Home");
//        }

//        // ========== LOCKOUT PAGE ==========
//        [HttpGet]
//        [AllowAnonymous]
//        public IActionResult Lockout()
//        {
//            return View();
//        }
//    }
//}

using AUCTIONSYSTEM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AUCTIONSYSTEM.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ========== REGISTER GET ==========
        [HttpGet]
        public IActionResult Register() => View();

        // ========== REGISTER POST (FIXED FOR IMMEDIATE VERIFICATION) ==========
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // TEMPORARY FIX: Sign user in immediately to test database save and routing
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    TempData["SuccessMessage"] = "Registration successful! You have been logged in."; // Enhanced message

                    return RedirectToAction("Dashboard", "Auction"); // Redirect to Dashboard
                }

                // If creation failed, add errors to ModelState for display on the view
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                TempData["ErrorMessage"] = "Registration failed. See errors below."; // Indicate a failure
            }

            return View(model);
        }

        // ========== LOGIN GET ==========
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // ========== LOGIN POST ==========
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
              model.Email,
              model.Password,
              model.RememberMe,
              lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Dashboard", "Auction");
            }

            if (result.IsLockedOut)
                return RedirectToAction(nameof(Lockout));

            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }

        // ========== LOGOUT ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // ========== LOCKOUT PAGE ==========
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Lockout()
        {
            return View();
        }
    }
}