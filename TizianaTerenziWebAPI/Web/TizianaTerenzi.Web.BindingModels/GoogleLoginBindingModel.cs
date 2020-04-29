namespace TizianaTerenzi.Web.BindingModels
{
    public class GoogleLoginBindingModel
    {
        public string Id { get; set; } // userId

        public string Provider { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }
    }
}
