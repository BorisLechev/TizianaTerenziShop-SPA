namespace TizianaTerenzi.Services.Models
{
    public class ProductsNotesServiceModel
    {
        public int Id { get; set; }

        public string ProductId { get; set; }

        public ProductServiceModel Product { get; set; }

        public string NoteId { get; set; }

        public NoteServiceModel Note { get; set; }
    }
}
