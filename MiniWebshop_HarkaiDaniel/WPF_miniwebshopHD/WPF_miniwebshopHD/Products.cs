using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_miniwebshopHD
{
    internal class Products
    {
        public int id { get; set; }
        public string name { get; set; }
        public double price { get; set; }
        public string category { get; set; }
        public bool inStock  { get; set; }
    }
}
