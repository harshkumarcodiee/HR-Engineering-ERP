using HREngineeringERP.Data;
using HREngineeringERP.Models;
using HREngineeringERP.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HREngineeringERP.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public CustomersController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var customers = dbContext.Customers.ToList();

            return View(customers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                dbContext.Customers.Add(customer);

                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(customer);
        }
        public IActionResult Ledger(int id)
        {
            var customer =
                dbContext.Customers
                .FirstOrDefault(c => c.Id == id);

            if (customer == null)
            {
                return NotFound();
            }

            var invoices =
                dbContext.Invoices
                .Where(i =>
                    i.BillTo == customer.CustomerName)
                .ToList();

            var model =
                new CustomerLedgerViewModel
                {
                    CustomerName =
                        customer.CustomerName,

                    PendingAmount =
                        customer.PendingAmount,

                    TotalInvoices =
                        invoices.Sum(i =>
                            i.FinalTotal),

                    Invoices =
                        invoices
                };

            return View(model);
        }
    }
}