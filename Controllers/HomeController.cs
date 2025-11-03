using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using HW03.Models;

namespace HW03.Controllers
{
    public class HomeController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        public async Task<ActionResult> Index(string brandFilter, string categoryFilter)
        {
            
            var staff = await db.staffs.ToListAsync();

            var customers = await db.customers.ToListAsync();

            var products = await db.products
                .Include(p => p.brand)

                .Include(p => p.category)

                .ToListAsync();
            var stores = await db.stores.ToListAsync();

            
            if (!string.IsNullOrEmpty(brandFilter) && brandFilter != "All")
                products = products.Where(p => p.brand.brand_name == brandFilter).ToList();

            if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All")
                products = products.Where(p => p.category.category_name == categoryFilter).ToList();

            
            var vm = new HomeViewModel
            {
                StaffList = staff,

                CustomerList = customers,

                ProductList = products,
                StoreList = stores,

                SelectedBrand = brandFilter ?? "All",

                SelectedCategory = categoryFilter ?? "All"
            };

            
            ViewBag.Brands = (new List<string> { "All" })
                .Concat(products.Select(p => p.brand.brand_name).Distinct())
                .ToList();

            ViewBag.Categories = (new List<string> { "All" })
                .Concat(products.Select(p => p.category.category_name).Distinct())
                .ToList();

            ViewBag.Stores = new SelectList(stores, "store_id", "store_name");

            return View(vm);
        }

        
        [HttpPost]
        public async Task<ActionResult> CreateStaff(string first_name, string last_name, string email, string phone, int store_id)
        {
            var newStaff = new staff
            {
                first_name = first_name,

                last_name = last_name,
                email = email,


                phone = phone,
                store_id = store_id
            };

            db.staffs.Add(newStaff);
            await db.SaveChangesAsync();

            TempData["Message"] = $"New staff member {first_name} {last_name} created successfully!";
            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public async Task<ActionResult> CreateCustomer(string first_name, string last_name, string email, string phone, string city)
        {
            var newCustomer = new customer
            {
                first_name = first_name,

                last_name = last_name,
                email = email,

                phone = phone,
                city = city
            };

            db.customers.Add(newCustomer);
            await db.SaveChangesAsync();

            TempData["Message"] = $"New customer {first_name} {last_name} created successfully!";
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
