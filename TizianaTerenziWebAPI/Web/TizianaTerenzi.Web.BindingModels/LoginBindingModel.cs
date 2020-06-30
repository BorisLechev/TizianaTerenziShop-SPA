namespace TizianaTerenzi.Web.BindingModels
{
    using System.ComponentModel.DataAnnotations;

    public class LoginBindingModel
    {
        private const int passwordMinLength = 8;

        private const int passwordMaxLength = 30;

        [Required]
        [EmailAddress(ErrorMessage = "Please enter valid email address.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(passwordMaxLength, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = passwordMinLength)]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }
}
