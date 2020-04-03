namespace TizianaTerenzi.Data.Models
{
    using System.Collections.Generic;
    using TizianaTerenzi.Data.Common;

    public class FragranceGroup : BaseModel<int>
    {
        public FragranceGroup()
        {
            this.Products = new List<Product>();
        }

        public string Name { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
