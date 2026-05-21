using HREngineeringERP.Data;
using HREngineeringERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HREngineeringERP.Controllers
{
    public class ProductionsController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public ProductionsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var productions = dbContext.Productions
                .Include(p => p.Product)
                .ToList();

            return View(productions);
        }

        public IActionResult Create()
        {
            ViewBag.Products = new SelectList(
                dbContext.Products,
                "Id",
                "ProductName");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Production production)
        {
            if (!ModelState.IsValid)
            {
                return Content("Model Invalid");
            }

            dbContext.Productions.Add(production);

            var product = dbContext.Products
                .FirstOrDefault(p => p.Id == production.ProductId);

            if (product != null)
            {
                product.StockQuantity += production.QuantityProduced;
            }

            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        //ViewBag.Products = new SelectList(
        //        dbContext.Products,
        //        "Id",
        //        "ProductName");

        //    return View(production);
        //}

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var production = dbContext.Productions.Find(id);

            if (production == null)
            {
                return NotFound();
            }

            ViewBag.Products = new SelectList(
                dbContext.Products,
                "Id",
                "ProductName");

            return View(production);
        }

        // POST: Edit
        [HttpPost]
        public IActionResult Edit(Production production)
        {
            if (ModelState.IsValid)
            {
                dbContext.Productions.Update(production);

                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Products = new SelectList(
                dbContext.Products,
                "Id",
                "ProductName");

            return View(production);
        }

        // GET: Delete
        public IActionResult Delete(int id)
        {
            var production = dbContext.Productions
                .Include(p => p.Product)
                .FirstOrDefault(p => p.Id == id);

            if (production == null)
            {
                return NotFound();
            }

            return View(production);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var production = dbContext.Productions.Find(id);

            if (production != null)
            {
                dbContext.Productions.Remove(production);

                dbContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}