using System;
using System.Linq;
using System.Web.Mvc;
using HW03.Models;
using System.Collections.Generic;

namespace HW03.Controllers
{
    public class ReportController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        
        public ActionResult Index()
        {
            var model = new ReportViewModel();

            
            DateTime startDate = DateTime.Now.AddYears(-10);
            DateTime endDate = DateTime.Now;

            
            model.TopProducts = (from oi in db.order_items
                                 join o in db.orders on oi.order_id equals o.order_id
                                 join p in db.products on oi.product_id equals p.product_id
                                 join b in db.brands on p.brand_id equals b.brand_id
                                 join c in db.categories on p.category_id equals c.category_id
                                 where o.order_date >= startDate && o.order_date <= endDate
                                 group oi by new
                                 {
                                     p.product_id,

                                     p.product_name,

                                     BrandName = b.brand_name,

                                     CategoryName = c.category_name
                                 } into g
                                 select new ReportViewModel.ProductSales
                                 {
                                     ProductID = g.Key.product_id,

                                     ProductName = g.Key.product_name,

                                     Brand = g.Key.BrandName,

                                     Category = g.Key.CategoryName,

                                     QuantitySold = g.Sum(x => x.quantity)
                                 })
                                .OrderByDescending(p => p.QuantitySold)
                                .ToList();

            
            if (model.TopProducts == null)
                model.TopProducts = new List<ReportViewModel.ProductSales>();

            
            ViewBag.TotalQuantity = model.TopProducts.Sum(p => p.QuantitySold);
            ViewBag.ProductCount = model.TopProducts.Count;

            return View(model);
        }

        
        [HttpPost]
        public ActionResult SavePdf(string fileName, string base64Data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(base64Data))
                    return Json(new { success = false, message = "Invalid data" });

                var folderPath = Server.MapPath("~/SavedReports/");
                if (!System.IO.Directory.Exists(folderPath))
                    System.IO.Directory.CreateDirectory(folderPath);

                var base64 = base64Data.Contains(",") ? base64Data.Split(',')[1] : base64Data;

                var bytes = Convert.FromBase64String(base64);

                var path = System.IO.Path.Combine(folderPath, fileName + ".pdf");

                System.IO.File.WriteAllBytes(path, bytes);

                return Json(new { success = true, filePath = path });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
