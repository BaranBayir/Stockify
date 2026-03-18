using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
        public string CategoryName{ get; set; }
        public string SupplierName { get; set; }
        public Guid CategoryID { get; set; }
        public Guid SupplierID { get; set; }
    }
}
