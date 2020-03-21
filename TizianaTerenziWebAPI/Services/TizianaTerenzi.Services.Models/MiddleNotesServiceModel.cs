namespace TizianaTerenzi.Services.Models
{
    using System.Collections.Generic;

    public class MiddleNoteServiceModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<ProductsNotesServiceModel> Products { get; set; }
    }
}
