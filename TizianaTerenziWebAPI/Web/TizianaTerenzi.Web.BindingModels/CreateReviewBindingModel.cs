namespace TizianaTerenzi.Web.BindingModels
{
    using System.ComponentModel.DataAnnotations;

    public class CreateReviewBindingModel
    {
        private const int minReviewLength = 4;

        private const string errorMessage = "Review Text should be at least 4 characters long.";

        [Required]
        [MinLength(minReviewLength, ErrorMessage = errorMessage)]
        public string Review { get; set; }
    }
}
