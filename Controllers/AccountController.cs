using DocumentFormat.OpenXml.Spreadsheet;
using HREngineeringERP.Data;
using HREngineeringERP.Models;
using Microsoft.AspNetCore.Mvc;

namespace HREngineeringERP.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public AccountController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // REGISTER

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                dbContext.Users.Add(user);

                dbContext.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }

        // LOGIN

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User loginUser)
        {
            var user = dbContext.Users.FirstOrDefault(u =>
                u.Username == loginUser.Username &&
                u.Password == loginUser.Password);

            if (user != null)
            {
                HttpContext.Session.SetString(
                    "Username",
                    user.Username);

                HttpContext.Session.SetString(
                    "UserRole",
                    user.Role);

                // ACTIVITY LOG

                dbContext.ActivityLogs.Add(
                    new ActivityLog
                    {
                        Username = user.Username,

                        Action = "Logged In"
                    });

                dbContext.SaveChanges();

                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            ViewBag.Error =
                "Invalid Username or Password";

            return View();
        }

        // LOGOUT

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

        // ACCESS DENIED

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}