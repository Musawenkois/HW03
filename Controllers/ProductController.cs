using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using HW03.Models;

namespace HW03.Controllers
{
    public class ProductController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        
        public async Task<ActionResult> Index()
        {
            var products = await db.products.Include(p => p.brand)
                                            .Include(p => p.category)
                                            .ToListAsync();
            var brands = await db.brands.ToListAsync();
            var categories = await db.categories.ToListAsync();

            var vm = new ProductViewModel
            {
                ProductList = products,
                BrandList = brands,
                CategoryList = categories
            };

            return View(vm);
        }

        
        [HttpPost]
        public async Task<ActionResult> Create(product newProduct)
        {
            if (ModelState.IsValid)
            {
                db.products.Add(newProduct);
                await db.SaveChangesAsync();
                TempData["Message"] = $"Product {newProduct.product_name} created.";
            }
            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public async Task<ActionResult> Update(product updatedProduct)
        {
            if (ModelState.IsValid)
            {
                
                var existingProduct = await db.products.FindAsync(updatedProduct.product_id);
                if (existingProduct != null)
                {
                    existingProduct.product_name = updatedProduct.product_name;

                    existingProduct.brand_id = updatedProduct.brand_id;
                    existingProduct.category_id = updatedProduct.category_id;

                    existingProduct.model_year = updatedProduct.model_year;

                    existingProduct.list_price = updatedProduct.list_price;

                    await db.SaveChangesAsync();
                    TempData["Message"] = $"Product {existingProduct.product_name} updated.";
                }
            }
            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public async Task<ActionResult> Delete(int id)
        {
            var product = await db.products.FindAsync(id);
            if (product != null)
            {
                db.products.Remove(product);
                await db.SaveChangesAsync();
                TempData["Message"] = $"Product {product.product_name} deleted.";
            }
            return RedirectToAction("Index");
        }

        
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
