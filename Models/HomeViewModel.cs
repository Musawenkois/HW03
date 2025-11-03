using System.Collections.Generic;

namespace HW03.Models
{
    public class HomeViewModel
    {
        public List<staff> StaffList { get; set; }

        public List<customer> CustomerList { get; set; }

        public List<product> ProductList { get; set; }

        public List<store> StoreList { get; set; }  

        public string SelectedBrand { get; set; }

        public string SelectedCategory { get; set; }
    }
}
