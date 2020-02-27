namespace TizianaTerenzi.Web.ViewModels.Orders
{
    using System;
    using System.Collections.Generic;

    public class OrderViewModel
    {
        public string Id { get; set; }

        public string IssuerId { get; set; }

        public string IssuerEmail { get; set; }

        public DateTime IssuedOn { get; set; }

        public string Status { get; set; }

        public IEnumerable<OrderProductViewModel> OrderProducts { get; set; }
    }
}
