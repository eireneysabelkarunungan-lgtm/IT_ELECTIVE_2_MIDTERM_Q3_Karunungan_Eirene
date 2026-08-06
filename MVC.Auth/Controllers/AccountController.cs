using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC.Auth.Data;
using MVC.Auth.Models;
using System.Security.Claims;

namespace MVC.Auth.Controllers
{
    public class AccountController : Controller
    {
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            //check if the user exists in the database
            var user = FakeDbContext.Users.FirstOrDefault(a => a.Email == model.Email);

            //if user is null, return to login page with error message
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            //if account is already locked, block login regardless of password
            if (user.IsLocked)
            {
                ModelState.AddModelError(string.Empty, "This account is locked. Please contact an administrator or reset your password.");
                return View(model);
            }

            //wrong password: increment the failed attempt counter
            if (user.Password != model.Password)
            {
                user.FailedLoginAttempts++;

                //lock the account after 3 failed attempts
                if (user.FailedLoginAttempts >= 3)
                {
                    user.IsLocked = true;
                    ModelState.AddModelError(string.Empty, "Account locked after 3 failed attempts.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password.");
                }

                return View(model);
            }

            //successful login — reset the failed attempt counter
            user.FailedLoginAttempts = 0;

            // create claims for the user, these claims will be stored in the authentication cookie
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Country, "Philippines"),
                new Claim("Course","BSIT"),
            };

            // create a claims identity with the claims and the authentication scheme
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // create a claims principal with the claims identity
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            //clear the authentication cookie so the user is signed out
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            //look up the user by email
            var user = FakeDbContext.Users.FirstOrDefault(a => a.Email == model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "No account found with that email.");
                return View(model);
            }

            //simulate a reset-token email flow by going straight to the reset page
            return RedirectToAction("ResetPassword", new { email = user.Email });
        }

        [AllowAnonymous]
        public IActionResult ResetPassword(string email)
        {
            return View(new ResetPasswordViewModel { Email = email });
        }

        [AllowAnonymous]
        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = FakeDbContext.Users.FirstOrDefault(a => a.Email == model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid request.");
                return View(model);
            }

            //set the new password and clear any lockout state
            user.Password = model.NewPassword;
            user.IsLocked = false;
            user.FailedLoginAttempts = 0;

            return RedirectToAction("Login");
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            //identify the current user from the authentication cookie's email claim
            var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = FakeDbContext.Users.FirstOrDefault(a => a.Email == email);

            //verify the current password before allowing the change
            if (user == null || user.Password != model.CurrentPassword)
            {
                ModelState.AddModelError(string.Empty, "Current password is incorrect.");
                return View(model);
            }

            user.Password = model.NewPassword;
            ViewBag.Success = "Password updated successfully.";
            return View();
        }
    }
}