using HREngineeringERP.Data;
using HREngineeringERP.Models;
using HREngineeringERP.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

namespace HREngineeringERP.Controllers
{
    public class InvoicesController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public InvoicesController(
            ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var invoices =
                dbContext.Invoices.ToList();

            return View(invoices);
        }
        // OPEN INVOICE FORM

        public IActionResult Create(int id)
        {
            var order = dbContext.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o =>
                    o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            string invoiceNumber =
                "INV-" + (1000 + order.Id);

            var model =
                new InvoiceViewModel
                {
                    Order = order,

                    InvoiceNumber =
                        invoiceNumber,

                    InvoiceDate =
                        DateTime.Now
                };

            return View(model);
        }

        // GENERATE PDF

        [HttpPost]
        public IActionResult GenerateInvoice(
            InvoiceViewModel model)
        {
            var order = dbContext.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o =>
                    o.Id == model.Order!.Id);

            if (order == null)
            {
                return Content(
                    "Order Not Found");
            }

            model.Order = order;
            decimal subtotal =
                (order.OrderItems
                    ?? new List<HREngineeringERP.Models.OrderItem>())
                .Sum(i =>
                    i.Quantity * i.Price);

            decimal cgst =
                subtotal * 9 / 100;

            decimal sgst =
                subtotal * 9 / 100;

            decimal final =
                subtotal + cgst + sgst;

            // SAVE INVOICE

            var invoice = new Invoice
            {
                OrderId = order.Id,

                InvoiceNumber =
                    model.InvoiceNumber,

                InvoiceDate =
                    model.InvoiceDate,

                BillTo =
                    model.BillTo,

                BillToGST =
                    model.BillToGST,

                ShipTo =
                    model.ShipTo,

                ShipToGST =
                    model.ShipToGST,

                SubTotal =
                    subtotal,

                CGST =
                    cgst,

                SGST =
                    sgst,

                FinalTotal =
                    final
            };

            dbContext.Invoices.Add(invoice);

            dbContext.SaveChanges();

            return new ViewAsPdf(
                "GenerateInvoice",
                model)
            {
                FileName =
                    $"{model.InvoiceNumber}.pdf"
            };
        }
    }
}