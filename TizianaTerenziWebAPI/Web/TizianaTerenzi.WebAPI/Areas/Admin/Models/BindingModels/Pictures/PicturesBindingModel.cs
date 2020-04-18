namespace TizianaTerenzi.WebAPI.Areas.Admin.Models.BindingModels.Pictures
{
    using Microsoft.AspNetCore.Http;
    using System.ComponentModel.DataAnnotations;

    public class PicturesBindingModel
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Picture is required.")]
        public IFormFile Picture { get; set; }
    }
}
