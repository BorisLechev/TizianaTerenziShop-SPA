namespace TizianaTerenzi.Services.Models
{
    using System;

    public class ReviewServiceModel
    {
        public string Id { get; set; }

        public string ReviewText { get; set; }

        public string IssuerUsername { get; set; }

        public DateTime LastModified { get; set; }
    }
}
