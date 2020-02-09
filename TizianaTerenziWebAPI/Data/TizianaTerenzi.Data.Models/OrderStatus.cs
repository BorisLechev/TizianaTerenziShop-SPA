namespace TizianaTerenzi.Data.Models
{
    using TizianaTerenzi.Data.Common;

    public class OrderStatus : BaseModel<int>
    {
        public string Name { get; set; }
    }
}
