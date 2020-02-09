namespace TizianaTerenzi.Data.Models
{
    using System;
    using System.Collections.Generic;
    using TizianaTerenzi.Data.Common;

    public class Order : BaseModel<string>
    {
        public Order()
        {
            this.Products = new List<OrderProduct>();
        }

        public string IssuerId { get; set; }

        public ApplicationUser Issuer { get; set; }

        public int StatusId { get; set; }

        public OrderStatus Status { get; set; }

        public DateTime IssuedOn { get; set; }

        public ICollection<OrderProduct> Products { get; set; }
    }
}
