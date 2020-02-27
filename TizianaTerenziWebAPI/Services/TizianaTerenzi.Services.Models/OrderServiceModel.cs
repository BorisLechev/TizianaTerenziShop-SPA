namespace TizianaTerenzi.Services.Models
{
    using System;
    using System.Collections.Generic;

    public class OrderServiceModel
    {
        public string Id { get; set; }

        public string IssuerId { get; set; }

        public string IssuerEmail { get; set; }

        //public string Status { get; set; }
        public int StatusId { get; set; }

        public OrderStatusServiceModel Status { get; set; }

        public DateTime IssuedOn { get; set; }

        public IEnumerable<OrderProductServiceModel> OrderProducts { get; set; }
    }
}
