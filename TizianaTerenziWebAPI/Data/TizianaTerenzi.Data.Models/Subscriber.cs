namespace TizianaTerenzi.Data.Models
{
    using TizianaTerenzi.Data.Common;

    public class Subscriber : BaseModel<string>
    {
        public string Email { get; set; }
    }
}
