using HREngineeringERP.Data;
using HREngineeringERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HREngineeringERP.Controllers
{
    public class AttendancesController
        : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public AttendancesController(
            ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // INDEX

        public IActionResult Index(
            DateTime? date,
            int? month,
            int? year)
        {
            DateTime selectedDate =
                date ?? DateTime.Today;

            int selectedMonth =
                month ?? selectedDate.Month;

            int selectedYear =
                year ?? selectedDate.Year;

            var attendances =
                dbContext.Attendances
                    .Include(a => a.Employee)
                    .Where(a =>

                        a.AttendanceDate.Month
                            == selectedMonth

                        &&

                        a.AttendanceDate.Year
                            == selectedYear

                        &&

                        (!date.HasValue ||

                         a.AttendanceDate.Date
                            == selectedDate.Date))
                    .OrderByDescending(a =>
                        a.AttendanceDate)
                    .ToList();

            ViewBag.SelectedDate =
                selectedDate
                    .ToString("yyyy-MM-dd");

            ViewBag.SelectedMonth =
                selectedMonth;

            ViewBag.SelectedYear =
                selectedYear;

            return View(attendances);
        }
        public IActionResult MonthlySummary(
    int? month,
    int? year)
        {
            int selectedMonth =
                month ?? DateTime.Now.Month;

            int selectedYear =
                year ?? DateTime.Now.Year;

            var summary = dbContext.Attendances
                .Include(a => a.Employee)
                .Where(a =>
                    a.AttendanceDate.Month ==
                        selectedMonth
                    &&
                    a.AttendanceDate.Year ==
                        selectedYear)
                .GroupBy(a =>
                    a.Employee!.EmployeeName)
                .Select(g => new
                {
                    EmployeeName = g.Key,

                    TotalDays =
                        g.Count(),

                    TotalHours =
                        g.Sum(x =>
                            x.WorkingHours)
                })
                .ToList();

            ViewBag.SelectedMonth =
                selectedMonth;

            ViewBag.SelectedYear =
                selectedYear;

            return View(summary);
        }
        // CREATE GET

        public IActionResult Create()
        {
            ViewBag.Employees =
                new SelectList(
                    dbContext.Employees,
                    "Id",
                    "EmployeeName");

            return View();
        }

        // CREATE POST

        [HttpPost]
        public IActionResult Create(
     Attendance attendance)
        {
            // CHECK DUPLICATE ATTENDANCE

            bool alreadyMarked =
                dbContext.Attendances.Any(a =>

                    a.EmployeeId ==
                        attendance.EmployeeId

                    &&

                    a.AttendanceDate.Date ==
                        attendance.AttendanceDate.Date
                );

            if (alreadyMarked)
            {
                ViewBag.Error =
                    "Attendance already marked for this employee today.";

                ViewBag.Employees =
                    new SelectList(
                        dbContext.Employees,
                        "Id",
                        "EmployeeName");

                return View(attendance);
            }

            if (ModelState.IsValid)
            {
                attendance.WorkingHours =
                    (attendance.CheckOutTime -
                     attendance.CheckInTime)
                    .TotalHours;

                dbContext.Attendances
                    .Add(attendance);

                dbContext.SaveChanges();

                return RedirectToAction(
                    "Index");
            }

            ViewBag.Employees =
                new SelectList(
                    dbContext.Employees,
                    "Id",
                    "EmployeeName");

            return View(attendance);
        }

    }
}