namespace TizianaTerenzi.WebAPI.Areas.Admin.Models.BindingModels.DiscountCodes
{
    using System.ComponentModel.DataAnnotations;

    public class DiscountCodesBindingModel
    {
        private const int NameMinimumLength = 3;
        private const int NameMaximumLength = 30;
        
        private const double minimumDiscount = 1.00;
        private const double maximumDiscount = 100.00;

        private const string NameErrorMessage = "Discount code should be at least 3 characters long and not more than 30.";
        private const string discountErrorMessage = "Discount should be at least 1% and no more than 100%.";

        [Required(ErrorMessage = NameErrorMessage)]
        [StringLength(NameMaximumLength, MinimumLength = NameMinimumLength, ErrorMessage = NameErrorMessage)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(minimumDiscount, maximumDiscount, ErrorMessage = discountErrorMessage)]
        public double Discount { get; set; }
    }
}
