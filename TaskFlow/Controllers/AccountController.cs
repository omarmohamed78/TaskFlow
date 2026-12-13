using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Context;
using TaskFlow.Models;
using TaskFlow.ViewModels;

namespace TaskFlow.Controllers
{
    public class AccountController : Controller
    {
        AppDbContext _context = new AppDbContext();
        PasswordHasher<User> _hasher = new PasswordHasher<User>();

        // GET: Account/Register
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: Account/SaveRegister
        [HttpPost]
        public IActionResult SaveRegister(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Register", model);

            var email = model.Email.Trim().ToLower();

            if (_context.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError("Email", "This email is already registered");
                return View("Register", model);
            }

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = email,
                Role = UserRole.Member
            };
            user.PasswordHash = _hasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["Success"] = "Account created. Please log in.";
            return RedirectToAction("Login");
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        // POST: Account/SaveLogin
        [HttpPost]
        public IActionResult SaveLogin(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Login", model);

            var email = model.Email.Trim().ToLower();
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null || !PasswordIsCorrect(user, model.Password))
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View("Login", model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());

            return RedirectToAction("Index", "Project");
        }

        // POST: Account/Logout
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private bool PasswordIsCorrect(User user, string password)
        {
            try
            {
                var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
                return result != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}