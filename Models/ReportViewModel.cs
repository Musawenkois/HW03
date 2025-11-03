using System.Collections.Generic;

namespace HW03.Models
{
    public class ReportViewModel
    {
        public class ProductSales
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string Brand { get; set; }
            public string Category { get; set; }
            public int QuantitySold { get; set; }
        }

        public List<ProductSales> TopProducts { get; set; }
    }
}
