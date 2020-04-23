namespace TizianaTerenzi.Web.BindingModels
{
    using System.ComponentModel.DataAnnotations;

    public class SubscribeBindingModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
}
