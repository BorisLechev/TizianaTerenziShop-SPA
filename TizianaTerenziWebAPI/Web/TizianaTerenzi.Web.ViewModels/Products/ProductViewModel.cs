namespace TizianaTerenzi.Web.ViewModels.Products
{
    using System.Collections.Generic;

    public class ProductViewModel
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public string Picture { get; set; }

        public IEnumerable<string> Notes { get; set; }
        //public IEnumerable<string> TopNotes { get; set; }
        //public IEnumerable<string> MiddleNotes { get; set; }
        //public IEnumerable<string> BaseNotes { get; set; }


        public string ProductType { get; set; }

        public string ProductGroup { get; set; }

        public IEnumerable<string> Reviews { get; set; }

        public int YearOfManufacture { get; set; } // beshe DateTime
    }
}
