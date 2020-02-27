namespace TizianaTerenzi.Web.BindingModels
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class OrderBindingModel
    {
        [Required]
        public IEnumerable<OrderProductBindingModel> OrderProducts { get; set; }
    }
}
