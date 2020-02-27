using System;
using System.Collections.Generic;
using System.Text;

namespace TizianaTerenzi.Web.ViewModels.Orders
{
    public class OrderProductViewModel
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}
