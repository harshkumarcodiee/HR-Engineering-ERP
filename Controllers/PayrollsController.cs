using HREngineeringERP.Data;
using HREngineeringERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HREngineeringERP.Controllers
{
    public class PayrollsController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public PayrollsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var payrolls = dbContext.Payrolls
                .Include(p => p.Employee)
                .ToList();

            return View(payrolls);
        }

        public IActionResult Create()
        {
            ViewBag.Employees =
                new SelectList(
                    dbContext.Employees,
                    "Id",
                    "EmployeeName");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Payroll payroll)
        {
            if (ModelState.IsValid)
            {
                var attendanceRecords =
                    dbContext.Attendances
                    .Where(a =>
                        a.EmployeeId == payroll.EmployeeId &&
                        a.AttendanceDate.Month == payroll.Month &&
                        a.AttendanceDate.Year == payroll.Year)
                    .ToList();

                payroll.TotalWorkingDays =
                    attendanceRecords.Count;

                payroll.TotalWorkingHours =
                    attendanceRecords.Sum(a =>
                        a.WorkingHours);

                payroll.FinalSalary =
                    payroll.BasicSalary *
                    payroll.TotalWorkingDays / 30;

                dbContext.Payrolls.Add(payroll);

                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Employees =
                new SelectList(
                    dbContext.Employees,
                    "Id",
                    "EmployeeName");

            return View(payroll);
        }
    }
}