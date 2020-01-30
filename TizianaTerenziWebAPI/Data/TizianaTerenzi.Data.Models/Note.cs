namespace TizianaTerenzi.Data.Models
{
    using System.Collections.Generic;

    public class Note : BaseModel<int>
    {
        public Note()
        {
            this.Products = new List<ProductsNotes>();
        }

        public string Name { get; set; }

        public ICollection<ProductsNotes> Products { get; set; }
    }
}
