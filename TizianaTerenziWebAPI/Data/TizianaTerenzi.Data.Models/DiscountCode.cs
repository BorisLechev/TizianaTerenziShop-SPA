namespace TizianaTerenzi.Data.Models
{
    using TizianaTerenzi.Data.Common;

    public class DiscountCode : BaseModel<string>
    {
        public string Name { get; set; }

        public double Discount { get; set; }
    }
}
