namespace TizianaTerenzi.Services.Models
{
    using System;
    using System.Collections.Generic;

    public class ProductServiceModel
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public string Picture { get; set; }

        public List<ProductsNotesServiceModel> Notes { get; set; }

        public int ProductTypeId { get; set; }

        public ProductTypeServiceModel ProductType { get; set; }

        public int ProductGroupId { get; set; }

        public ProductGroupServiceModel ProductGroup { get; set; }

        public List<ReviewServiceModel> Reviews { get; set; }

        public int YearOfManufacture { get; set; } // beshe DateTime
    }
}
