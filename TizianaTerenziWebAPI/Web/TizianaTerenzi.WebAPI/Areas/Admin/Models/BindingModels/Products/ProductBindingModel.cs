namespace TizianaTerenzi.WebAPI.Areas.Admin.Models.Products.BindingModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ProductBindingModel
    {
        private const int NameMinimumLength = 2;
        private const int NameMaximumLength = 25;
        private const int DescriptionMinimumLength = 10;
        private const int DescriptionMaximumLength = 1500;
        private const string PictureRegexPattern = @"(https:)([/|.|\w|\s|-])*\.(?:jpg|png)";
        private const double MinimumPrice = 10;
        private const int MinimumYear = 1700;
        private const int MaximumYear = 2050;

        private const string NameErrorMessage = "Name should be at least 2 characters long and not more than 25.";
        private const string DescriptionErrorMessage = "Description should be at least 10 characters long and not more than 1500.";
        private const string PictureErrorMessage = "Picture URL should be valid.";
        private const string PriceErrorMessage = "Price should be at least €10.";
        private const string YearErrorMessage = "Year should be be after 1700.";

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(NameMaximumLength, MinimumLength = NameMinimumLength, ErrorMessage = NameErrorMessage)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(DescriptionMaximumLength, MinimumLength = DescriptionMinimumLength, ErrorMessage = DescriptionErrorMessage)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(MinimumPrice, double.MaxValue, ErrorMessage = PriceErrorMessage)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Picture URL is required.")]
        //[RegularExpression(pictureRegexPattern, ErrorMessage = pictureErrorMessage)]
        public string Picture { get; set; }

        public IEnumerable<string> Notes { get; set; }

        //[Required(ErrorMessage = "Product type is required.")]
        public string ProductType { get; set; }

        //[Required(ErrorMessage = "Product group is required.")]
        public string FragranceGroup { get; set; }

        [Required(ErrorMessage = "Year is required.")]
        [Range(MinimumYear, MaximumYear, ErrorMessage = YearErrorMessage)]
        public int YearOfManufacture { get; set; } // beshe DateTime
    }
}
