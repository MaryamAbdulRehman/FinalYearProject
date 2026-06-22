using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using FYPProject.Models;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

namespace FYPProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(model.Email) && !string.IsNullOrEmpty(model.Password))
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Dashboard");
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }

            return View(model);
        }

        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin([FromForm] string Email, [FromForm] string Password, [FromForm] bool RememberMe = false)
        {
            try
            {
                if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
                {
                    ModelState.AddModelError(string.Empty, "Email and password are required.");
                    return View();
                }

                _logger.LogInformation($"[AdminLogin] Attempting admin login for email: {Email}");

                // Find the user
                var user = await _userManager.FindByEmailAsync(Email);
                if (user == null)
                {
                    _logger.LogWarning($"[AdminLogin] User not found: {Email}");
                    ModelState.AddModelError(string.Empty, "Invalid admin credentials.");
                    return View();
                }

                // Check if user is in Admin or SuperAdmin role
                var isAdminRole = await _userManager.IsInRoleAsync(user, "Admin");
                var isSuperAdminRole = await _userManager.IsInRoleAsync(user, "SuperAdmin");

                if (!isAdminRole && !isSuperAdminRole)
                {
                    _logger.LogWarning($"[AdminLogin] User {Email} is not in Admin roles");
                    ModelState.AddModelError(string.Empty, "Access denied. Administrator privileges required.");
                    return View();
                }

                // Try password sign in
                var result = await _signInManager.PasswordSignInAsync(
                    Email, Password, RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"[AdminLogin] Admin login successful for {Email}");
                    return RedirectToAction("Index", "Admin");
                }

                _logger.LogWarning($"[AdminLogin] Password authentication failed for {Email}");
                ModelState.AddModelError(string.Empty, "Invalid password.");
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[AdminLogin] Exception during admin login for {Email}");
                ModelState.AddModelError(string.Empty, $"Login error: {ex.Message}");
                return View();
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            // Request a redirect to the external login provider.
            var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            if (remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Error from external provider: {remoteError}");
                return View(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return RedirectToAction(nameof(Login));
            }

            // Sign in the user with this external login provider if the user already has a login.
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (result.Succeeded)
            {
                return LocalRedirect(returnUrl);
            }
            if (result.IsLockedOut)
            {
                return RedirectToAction("Lockout"); // Assuming Lockout action exists or handle appropriately
            }
            else
            {
                // If the user does not have an account, then ask the user to create an account.
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                if (email != null)
                {
                    var user = await _userManager.FindByEmailAsync(email);
                    if (user == null)
                    {
                        user = new ApplicationUser 
                        { 
                            UserName = email, 
                            Email = email,
                            FullName = info.Principal.FindFirstValue(ClaimTypes.Name)
                        };
                        await _userManager.CreateAsync(user);
                    }
                    await _userManager.AddLoginAsync(user, info);
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }

                return RedirectToAction(nameof(Login));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName
                };

                var result = await _userManager.CreateAsync(user, model.Password ?? string.Empty);

                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Dashboard");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(model.Email))
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    ViewBag.Message = "Password reset link has been sent to your email.";
                    return View("ForgotPasswordConfirmation");
                }

                ViewBag.Message = "If your email is registered, you will receive a password reset link.";
                return View("ForgotPasswordConfirmation");
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
