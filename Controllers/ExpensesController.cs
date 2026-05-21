using HREngineeringERP.Data;
using HREngineeringERP.Models;
using Microsoft.AspNetCore.Mvc;

namespace HREngineeringERP.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public ExpensesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var expenses = dbContext.Expenses.ToList();

            return View(expenses);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Expense expense)
        {
            if (ModelState.IsValid)
            {
                dbContext.Expenses.Add(expense);

                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(expense);
        }
    }
}