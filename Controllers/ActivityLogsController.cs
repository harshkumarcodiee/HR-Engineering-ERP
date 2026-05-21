using HREngineeringERP.Data;
using Microsoft.AspNetCore.Mvc;

namespace HREngineeringERP.Controllers
{
    public class ActivityLogsController
        : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public ActivityLogsController(
            ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var logs = dbContext.ActivityLogs
                .OrderByDescending(a =>
                    a.ActionTime)
                .ToList();

            return View(logs);
        }
    }
}