namespace TizianaTerenzi.Services.Models
{
    using System;

    public class ReviewServiceModel
    {
        public string Id { get; set; }

        public string Text { get; set; }

        public string ProductId { get; set; }

        public ProductServiceModel Product { get; set; }

        public string IssuerId { get; set; }

        public ApplicationUserServiceModel Issuer { get; set; }

        public DateTime LastModified { get; set; }
    }
}
