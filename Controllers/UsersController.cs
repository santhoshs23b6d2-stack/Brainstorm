
using Fathima.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fathima.Controllers
{
    public class UsersController : Controller
    {
        private readonly UserDbContext _db;

        public UsersController(UserDbContext db)
        {
            _db = db;
        }

        // GET: /Users/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Users/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ViewBag.Message = "Email and Password are required.";
                return View();
            }

            // Simple DB check: Email + Password (plain text)
            // ⚠ For production: store password hashes, not plain text.
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Email == Email && u.Password == Password);

            if (user == null)
            {
                ViewBag.Message = "Invalid email or password.";
                return View(); // Stay on Login
            }

            // Store minimal info in session (ensure non-null strings)
            HttpContext.Session.SetString("UserEmail", user.Email ?? string.Empty);
            HttpContext.Session.SetString("UserId", user.Id.ToString());

            // Redirect to Dashboard on success
            return RedirectToAction(nameof(Dashboard));
        }

        // GET: /Users/Dashboard
        [HttpGet]
        public IActionResult Dashboard()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            // Not logged in — redirect to Login
            if (string.IsNullOrEmpty(email))
                return RedirectToAction(nameof(Login));

            ViewBag.Email = email;
            return View();
        }

        // POST: /Users/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
