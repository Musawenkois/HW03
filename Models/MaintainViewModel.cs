using System.Collections.Generic;

namespace HW03.Models
{
    public class MaintainViewModel
    {
        public IEnumerable<staff> StaffList { get; set; }

        public IEnumerable<customer> CustomerList { get; set; }

        public IEnumerable<product> ProductList { get; set; }

        
        public IEnumerable<brand> BrandList { get; set; }

        public IEnumerable<category> CategoryList { get; set; }

        
        public IEnumerable<store> StoreList { get; set; }
    }
}
