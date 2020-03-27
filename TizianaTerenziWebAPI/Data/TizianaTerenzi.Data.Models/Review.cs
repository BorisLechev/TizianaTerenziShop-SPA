namespace TizianaTerenzi.Data.Models
{
    using System;
    using TizianaTerenzi.Data.Common;

    public class Review : BaseModel<string>
    {
        public string ReviewText { get; set; }

        public string ProductId { get; set; }

        public Product Product { get; set; }

        public string IssuerId { get; set; }

        public ApplicationUser Issuer { get; set; }

        public DateTime LastModified { get; set; }
    }
}
