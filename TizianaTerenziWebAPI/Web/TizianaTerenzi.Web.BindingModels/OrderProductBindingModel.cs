namespace TizianaTerenzi.Web.BindingModels
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class OrderProductBindingModel
    {
        private const double minPrice = 0.1;

        private const int minQuantity = 1;

        private const string priceErrorMessage = "Price should be a positive number.";

        private const string quantityErrorMessage = "Quantity should be a positive number.";

        [Required]
        public string Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(minPrice, Double.MaxValue, ErrorMessage = priceErrorMessage)]
        public decimal Price { get; set; }

        [Range(minQuantity, int.MaxValue, ErrorMessage = quantityErrorMessage)]
        public int Quantity { get; set; }
    }
}
