namespace TizianaTerenzi.WebAPI.Areas.Admin.Models.Products.BindingModels
{
    using Microsoft.AspNetCore.Http;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ProductBindingModel
    {
        private const int nameMinimumLength = 2;
        private const int nameMaximumLength = 25;
        private const int descriptionMinimumLength = 10;
        private const int descriptionMaximumLength = 1500;
        private const string pictureRegexPattern = @"(https:)([/|.|\w|\s|-])*\.(?:jpg|png)";
        private const double minimumPrice = 10;
        private const int minimumYear = 1700;
        private const int maximumYear = 2050;

        private const string nameErrorMessage = "Name should be at least 2 characters long and not more than 25.";
        private const string descriptionErrorMessage = "Description should be at least 10 characters long and not more than 1500.";
        private const string pictureErrorMessage = "Picture URL should be valid.";
        private const string priceErrorMessage = "Price should be at least €10.";
        private const string yearErrorMessage = "Year should be be after 1700.";

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(nameMaximumLength, MinimumLength = nameMinimumLength, ErrorMessage = nameErrorMessage)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(descriptionMaximumLength, MinimumLength = descriptionMinimumLength, ErrorMessage = descriptionErrorMessage)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(minimumPrice, Double.MaxValue, ErrorMessage = priceErrorMessage)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Picture URL is required.")]
        //[RegularExpression(pictureRegexPattern, ErrorMessage = pictureErrorMessage)]
        public IFormFile Picture { get; set; }

        public IEnumerable<string> Notes { get; set; }

        //[Required(ErrorMessage = "Product type is required.")]
        public string ProductType { get; set; }

        //[Required(ErrorMessage = "Product group is required.")]
        public string ProductGroup { get; set; }

        public IEnumerable<string> Reviews { get; set; }

        [Required(ErrorMessage = "Year is required.")]
        [Range(minimumYear, maximumYear, ErrorMessage = yearErrorMessage)]
        public int YearOfManufacture { get; set; } // beshe DateTime
    }
}
