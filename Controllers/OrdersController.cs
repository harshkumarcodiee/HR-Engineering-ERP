using HREngineeringERP.Data;
using HREngineeringERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HREngineeringERP.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public OrdersController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index(
     DateTime? date,
     int? month,
     int? year,
     int page = 1)
        {
            int pageSize = 5;

            DateTime selectedDate =
                date ?? DateTime.Today;

            int selectedMonth =
                month ?? selectedDate.Month;

            int selectedYear =
                year ?? selectedDate.Year;

            var query = dbContext.Orders
                .Include(o => o.OrderItems)
                .AsQueryable();

            // DATE FILTER

            if (date.HasValue)
            {
                query = query.Where(o =>
                    o.OrderDate.Date ==
                        selectedDate.Date);
            }

            // MONTH FILTER

            if (month.HasValue)
            {
                query = query.Where(o =>
                    o.OrderDate.Month ==
                        selectedMonth);
            }

            // YEAR FILTER

            if (year.HasValue)
            {
                query = query.Where(o =>
                    o.OrderDate.Year ==
                        selectedYear);
            }

            // LATEST FIRST

            query = query.OrderByDescending(o =>
                o.OrderDate);

            // TOTAL RECORDS

            int totalOrders = query.Count();

            // PAGINATION

            var orders = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // VIEWBAG

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages =
                (int)Math.Ceiling(
                    (double)totalOrders / pageSize);

            ViewBag.SelectedDate =
                selectedDate.ToString("yyyy-MM-dd");

            ViewBag.SelectedMonth =
                selectedMonth;

            ViewBag.SelectedYear =
                selectedYear;

            return View(orders);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(
    Order order,
    List<string> ProductNames,
    List<int> Quantities,
    List<decimal> Prices)
        {
            if (ModelState.IsValid)
            {
                decimal subtotal = 0;

                for (int i = 0; i < ProductNames.Count; i++)
                {
                    subtotal +=
                        Quantities[i] * Prices[i];
                }

                order.TotalAmount = subtotal;

                order.PendingAmount =
                    order.TotalAmount -
                    order.PaidAmount;

                order.PaymentStatus =
                    order.PendingAmount <= 0
                    ? "Paid"
                    : "Partial";

                dbContext.Orders.Add(order);

                dbContext.SaveChanges();

                for (int i = 0; i < ProductNames.Count; i++)
                {
                    var item = new OrderItem
                    {
                        OrderId = order.Id,

                        ProductName =
                            ProductNames[i],

                        Quantity =
                            Quantities[i],

                        Price =
                            Prices[i]
                    };

                    dbContext.OrderItems.Add(item);
                }

                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(order);
        }
        // GET: Edit
        public IActionResult Edit(int id)
        {
            var order = dbContext.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Edit
        [HttpPost]
        public IActionResult Edit(Order order)
        {
            if (ModelState.IsValid)
            {
                order.PendingAmount =
                    order.TotalAmount - order.PaidAmount;

                if (order.PendingAmount <= 0)
                {
                    order.PaymentStatus = "Paid";
                }
                else
                {
                    order.PaymentStatus = "Partial";
                }

                dbContext.Orders.Update(order);

                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(order);
        }
        // GET: Delete
        public IActionResult Delete(int id)
        {
            var order = dbContext.Orders.Find(id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var order = dbContext.Orders.Find(id);

            if (order != null)
            {
                dbContext.Orders.Remove(order);

                dbContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}