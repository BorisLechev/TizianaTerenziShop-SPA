namespace TizianaTerenzi.Web.ViewModels
{
    using System;

    public class ReviewViewModel
    {
        public string Id { get; set; }

        public string ReviewText { get; set; }

        public string IssuerUsername { get; set; }

        public DateTime LastModified { get; set; }
    }
}
