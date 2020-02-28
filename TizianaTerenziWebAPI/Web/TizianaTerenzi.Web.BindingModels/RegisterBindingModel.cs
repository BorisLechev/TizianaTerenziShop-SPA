namespace TizianaTerenzi.Web.BindingModels
{
    using System.ComponentModel.DataAnnotations;

    public class RegisterBindingModel
    {
        private const int minLength = 3;

        private const int maxLength = 30;

        private const int nameMinLength = 2;

        private const int passwordMinLength = 8;

        private const int passwordMaxLength = 30;

        [Required]
        [EmailAddress(ErrorMessage = "Please enter valid email address.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [RegularExpression("^[^@]*$", ErrorMessage = "Username should not contain @ symbol.")]
        [StringLength(maxLength, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = minLength)]
        [Display(Name = "Username")]
        public string Username { get; set; }

        //[Required]
        [StringLength(maxLength, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = nameMinLength)]
        [Display(Name = "First name")]
        public string FirstName { get; set; }


        //[Required]
        [StringLength(maxLength, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = nameMinLength)]
        [Display(Name = "Last name")]
        public string LastName { get; set; }

        [Required]
        [StringLength(passwordMaxLength, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = passwordMinLength)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
