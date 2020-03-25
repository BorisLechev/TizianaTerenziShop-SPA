namespace TizianaTerenzi.Services.Models
{
    using System.Collections.Generic;

    public class ProductServiceModel
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public string Picture { get; set; }

        public List<NoteServiceModel> Notes { get; set; }
        //public List<TopNoteServiceModel> TopNotes { get; set; }

        //public List<MiddleNoteServiceModel> MiddleNotes { get; set; }

        //public List<BaseNoteServiceModel> BaseNotes { get; set; }

        public int ProductTypeId { get; set; }

        public ProductTypeServiceModel ProductType { get; set; }

        public int ProductGroupId { get; set; }

        public ProductGroupServiceModel ProductGroup { get; set; }

        public List<ReviewServiceModel> Reviews { get; set; }

        public int YearOfManufacture { get; set; }
    }
}
