namespace TizianaTerenzi.Data.Models
{
    using TizianaTerenzi.Data.Common;

    public class ProductsMiddleNotes : BaseModel<int>
    {
        public string ProductId { get; set; }

        public Product Product { get; set; }

        public int NoteId { get; set; } // beshe string

        public Note Note { get; set; }
    }
}
