using HREngineeringERP.Data;
using HREngineeringERP.Models;
using Microsoft.AspNetCore.Mvc;

namespace HREngineeringERP.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public ProductsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Test()
        {
            return Content("Products Controller Working");
        }

        // GET: Products
        public IActionResult Index(string searchText)
        {
            try
            {
                var products = dbContext.Products.AsQueryable();

                if (!string.IsNullOrEmpty(searchText))
                {
                    products = products.Where(p =>
                        p.ProductName.Contains(searchText) ||
                        p.ProductType.Contains(searchText));
                }

                return View(products.ToList());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var product = dbContext.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Edit
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                dbContext.Products.Update(product);

                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(product);
        }
        // GET: Create
        public IActionResult Create()
        {
            return View();
        }


        // GET: Delete
        public IActionResult Delete(int id)
        {
            var product = dbContext.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = dbContext.Products.Find(id);

            if (product != null)
            {
                dbContext.Products.Remove(product);

                dbContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        // POST: Create
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                dbContext.Products.Add(product);
                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }
            dbContext.ActivityLogs.Add(
    new ActivityLog
    {
        Username =
            HttpContext.Session
                .GetString("Username")
                ?? "Unknown",

        Action =
            "Created Product: " +
            product.ProductName
    });

            dbContext.SaveChanges();

            return View(product);
        }
    }
}