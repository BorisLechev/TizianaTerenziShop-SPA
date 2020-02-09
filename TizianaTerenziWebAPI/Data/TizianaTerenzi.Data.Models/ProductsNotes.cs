namespace TizianaTerenzi.Data.Models
{
    using TizianaTerenzi.Data.Common;

    public class ProductsNotes : BaseModel<int>
    {
        public string ProductId { get; set; }

        public Product Product { get; set; }

        public string NoteId { get; set; }

        public Note Note { get; set; }
    }
}
