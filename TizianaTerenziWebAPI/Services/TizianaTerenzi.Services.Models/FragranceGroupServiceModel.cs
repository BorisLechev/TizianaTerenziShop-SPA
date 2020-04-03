namespace TizianaTerenzi.Services.Models
{
    using System.Collections.Generic;

    public class FragranceGroupServiceModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<ProductServiceModel> Products { get; set; }
    }
}
