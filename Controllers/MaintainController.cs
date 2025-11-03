using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using HW03.Models;

namespace HW03.Controllers
{
    public class MaintainController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        
        public async Task<ActionResult> Index()
        {
            var staff = await db.staffs.ToListAsync();
            var customers = await db.customers.ToListAsync();
            var products = await db.products.Include(p => p.brand)
                                           .Include(p => p.category)
                                           .ToListAsync();
            var brands = await db.brands.ToListAsync();
            var categories = await db.categories.ToListAsync();
            var stores = await db.stores.ToListAsync();

            var vm = new MaintainViewModel
            {
                StaffList = staff,
                CustomerList = customers,
                ProductList = products,
                BrandList = brands,
                CategoryList = categories,
                StoreList = stores
            };

            return View(vm);
        }

        
        [HttpPost]
        public async Task<ActionResult> CreateStaff(staff newStaff)
        {
            if (ModelState.IsValid)
            {
                if (newStaff.store_id == 0)
                {
                    TempData["Error"] = "Please select a valid store for the staff member.";
                    return RedirectToAction("Index");
                }

                db.staffs.Add(newStaff);
                await db.SaveChangesAsync();
                TempData["Message"] = $"Staff {newStaff.first_name} {newStaff.last_name} created.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> CreateCustomer(customer newCustomer)
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(newCustomer);
                await db.SaveChangesAsync();
                TempData["Message"] = $"Customer {newCustomer.first_name} {newCustomer.last_name} created.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> CreateProduct(product newProduct)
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
        public async Task<ActionResult> UpdateStaff(staff updatedStaff)
        {
            if (ModelState.IsValid)
            {
                var existingStaff = await db.staffs.FindAsync(updatedStaff.staff_id);
                if (existingStaff != null)
                {
                    existingStaff.first_name = updatedStaff.first_name;
                    existingStaff.last_name = updatedStaff.last_name;


                    existingStaff.email = updatedStaff.email;
                    existingStaff.phone = updatedStaff.phone;

                    existingStaff.store_id = updatedStaff.store_id;

                    await db.SaveChangesAsync();
                    TempData["Message"] = $"Staff {existingStaff.first_name} updated.";
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> UpdateCustomer(customer updatedCustomer)
        {
            if (ModelState.IsValid)
            {
                var existingCustomer = await db.customers.FindAsync(updatedCustomer.customer_id);
                if (existingCustomer != null)
                {
                    existingCustomer.first_name = updatedCustomer.first_name;

                    existingCustomer.last_name = updatedCustomer.last_name;
                    existingCustomer.email = updatedCustomer.email;


                    existingCustomer.phone = updatedCustomer.phone;
                    existingCustomer.city = updatedCustomer.city;

                    await db.SaveChangesAsync();
                    TempData["Message"] = $"Customer {existingCustomer.first_name} updated.";
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> UpdateProduct(product updatedProduct)
        {
            if (ModelState.IsValid)
            {
                var existing = await db.products.FindAsync(updatedProduct.product_id);
                if (existing != null)
                {
                    existing.product_name = updatedProduct.product_name;
                    existing.brand_id = updatedProduct.brand_id;

                    existing.category_id = updatedProduct.category_id;
                    existing.model_year = updatedProduct.model_year;


                    existing.list_price = updatedProduct.list_price;

                    await db.SaveChangesAsync();
                    TempData["Message"] = $"Product {existing.product_name} updated.";
                }
            }
            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);

            if (staff != null)
            {
                
                bool isManager = await db.staffs.AnyAsync(s => s.manager_id == id);
                if (isManager)
                {
                    TempData["Message"] = $"Cannot delete {staff.first_name} {staff.last_name} because they are a manager of other staff.";
                    return RedirectToAction("Index");
                }

                db.staffs.Remove(staff);
                await db.SaveChangesAsync();
                TempData["Message"] = $"Staff {staff.first_name} deleted.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> DeleteCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);



            if (customer != null)
            {
                db.customers.Remove(customer);
                await db.SaveChangesAsync();
                TempData["Message"] = $"Customer {customer.first_name} deleted.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> DeleteProduct(int id)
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
