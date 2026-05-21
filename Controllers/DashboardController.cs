using HREngineeringERP.Data;
using HREngineeringERP.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace HREngineeringERP.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public DashboardController(
            ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index(int? month)
        {
            // LOGIN CHECK

            var username =
                HttpContext.Session
                    .GetString("Username");

            if (username == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            int selectedMonth =
                month ?? DateTime.Now.Month;

            var orders = dbContext.Orders
                .Where(o =>
                    o.OrderDate.Month == selectedMonth);

            var invoices = dbContext.Invoices
                .Where(i =>
                    i.InvoiceDate.Month == selectedMonth);

            var expenses = dbContext.Expenses
                .Where(e =>
                    e.ExpenseDate.Month == selectedMonth);

            var model = new DashboardViewModel
            {
                SelectedMonth = selectedMonth,

                TotalOrders = orders.Count(),

                PendingOrders = orders
                    .Count(o =>
                        o.OrderStatus == "Pending"),

                CompletedOrders = orders
                    .Count(o =>
                        o.OrderStatus == "Completed"),

                TotalSales = invoices
                    .Sum(i =>
                        (decimal?)i.FinalTotal) ?? 0,

                TotalExpenses = expenses
                    .Sum(e =>
                        (decimal?)e.Amount) ?? 0,

                PendingBills = orders
                    .Sum(o =>
                        (decimal?)o.PendingAmount) ?? 0
            };

            ViewBag.Sales = model.TotalSales;

            ViewBag.Expenses = model.TotalExpenses;

            ViewBag.PendingBills = model.PendingBills;

            return View(model);
        }
    }
}