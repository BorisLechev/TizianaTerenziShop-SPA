namespace TizianaTerenzi.WebAPI.Areas.Admin.Models.Products.BindingModels
{
    using System.ComponentModel.DataAnnotations;

    public class NotesBindingModel
    {
        private const int NameMinimumLength = 3;
        private const int NameMaximumLength = 20;
        private const string NameErrorMessage = "Name should be at least 3 characters long and not more than 20.";

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(NameMaximumLength, MinimumLength = NameMinimumLength, ErrorMessage = NameErrorMessage)]
        public string Name { get; set; }
    }
}
