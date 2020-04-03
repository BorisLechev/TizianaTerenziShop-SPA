namespace TizianaTerenzi.Data.Models
{
    using System.Collections.Generic;
    using TizianaTerenzi.Data.Common;

    public class Product : BaseModel<string>
    {
        public Product()
        {
            this.Notes = new List<ProductsNotes>();
            //this.TopNotes = new List<ProductsTopNotes>();
            //this.MiddleNotes = new List<ProductsMiddleNotes>();
            //this.BaseNotes = new List<ProductsBaseNotes>();
            this.Reviews = new List<Review>();
        }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public string Picture { get; set; }

        public int ProductTypeId { get; set; }

        public ProductType ProductType { get; set; }

        public int FragranceGroupId { get; set; }

        public FragranceGroup FragranceGroup { get; set; }

        public ICollection<ProductsNotes> Notes { get; set; }
        //public ICollection<ProductsTopNotes> TopNotes { get; set; }

        //public ICollection<ProductsMiddleNotes> MiddleNotes { get; set; }

        //public ICollection<ProductsBaseNotes> BaseNotes { get; set; }

        public ICollection<Review> Reviews { get; set; }

        public int YearOfManufacture { get; set; }
    }
}
