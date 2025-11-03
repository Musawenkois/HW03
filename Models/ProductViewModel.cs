using System.Collections.Generic;

namespace HW03.Models
{
    public class ProductViewModel
    {
        public List<product> ProductList { get; set; }
        public List<brand> BrandList { get; set; }
        public List<category> CategoryList { get; set; }
    }
}
