namespace TizianaTerenzi.Data.Models
{
    using System;
    using System.Collections.Generic;
    using TizianaTerenzi.Data.Common;

    public class Product : BaseModel<string>
    {
        public Product()
        {
            this.Notes = new List<ProductsNotes>();
            this.Reviews = new List<Review>();
        }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public string Picture { get; set; }

        public ICollection<ProductsNotes> Notes { get; set; }

        public int ProductTypeId { get; set; }

        public ProductType ProductType { get; set; }

        public int ProductGroupId { get; set; }

        public ProductGroup ProductGroup { get; set; }

        public ICollection<Review> Reviews { get; set; }

        public DateTime YearOfManufacture { get; set; }
    }
}
