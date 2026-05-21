using HREngineeringERP.Data;
using HREngineeringERP.ViewModels;
using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using System.IO;

namespace HREngineeringERP.Controllers
{
	public class ReportsController : Controller
	{
		private readonly ApplicationDbContext dbContext;

		public ReportsController(
			ApplicationDbContext dbContext)
		{
			this.dbContext = dbContext;
		}

		// MONTHLY REPORT

		public IActionResult Monthly(
			int? month)
		{
			int selectedMonth =
				month ?? DateTime.Now.Month;

			var orders = dbContext.Orders
				.Where(o =>
					o.OrderDate.Month
						== selectedMonth);

			var invoices = dbContext.Invoices
				.Where(i =>
					i.InvoiceDate.Month
						== selectedMonth);

			var expenses = dbContext.Expenses
				.Where(e =>
					e.ExpenseDate.Month
						== selectedMonth);

			var model =
				new DashboardViewModel
				{
					SelectedMonth =
						selectedMonth,

					TotalOrders =
						orders.Count(),

					PendingOrders =
						orders.Count(o =>
							o.OrderStatus
								== "Pending"),

					CompletedOrders =
						orders.Count(o =>
							o.OrderStatus
								== "Completed"),

					TotalSales =
						invoices.Sum(i =>
							(decimal?)i.FinalTotal)
							?? 0,

					TotalExpenses =
						expenses.Sum(e =>
							(decimal?)e.Amount)
							?? 0,

					PendingBills =
						orders.Sum(o =>
							(decimal?)o.PendingAmount)
							?? 0
				};

			// GST COLLECTION

			ViewBag.GSTCollected =
				invoices.Sum(i =>
					(decimal?)
					(i.CGST + i.SGST))
					?? 0;

			return View(model);
		}

		// EXPORT ORDERS EXCEL

		public IActionResult ExportOrders()
		{
			var orders =
				dbContext.Orders.ToList();

			using (var workbook =
				new XLWorkbook())
			{
				var worksheet =
					workbook.Worksheets
						.Add("Orders");

				// HEADERS

				worksheet.Cell(1, 1).Value =
					"Customer";

				worksheet.Cell(1, 2).Value =
					"Invoice No";

				worksheet.Cell(1, 3).Value =
					"Total Amount";

				worksheet.Cell(1, 4).Value =
					"Pending Amount";

				worksheet.Cell(1, 5).Value =
					"Order Status";

				int row = 2;

				// DATA

				foreach (var order in orders)
				{
					worksheet.Cell(row, 1).Value =
						order.CustomerName;

					worksheet.Cell(row, 2).Value =
						order.InvoiceNumber;

					worksheet.Cell(row, 3).Value =
						order.TotalAmount;

					worksheet.Cell(row, 4).Value =
						order.PendingAmount;

					worksheet.Cell(row, 5).Value =
						order.OrderStatus;

					row++;
				}

				using (var stream =
					new MemoryStream())
				{
					workbook.SaveAs(stream);

					var content =
						stream.ToArray();

					return File(
						content,

						"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",

						"OrdersReport.xlsx");
				}
			}
		}
	}
}