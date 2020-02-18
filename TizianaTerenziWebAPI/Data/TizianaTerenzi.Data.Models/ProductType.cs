namespace TizianaTerenzi.Data.Models
{
    using System.Collections.Generic;
    using TizianaTerenzi.Data.Common;

    public class ProductType : BaseModel<int>
    {
        public ProductType()
        {
            this.Products = new List<Product>();
        }

        public string Name { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
