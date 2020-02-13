namespace TizianaTerenzi.Services.Models
{
    using System.Collections.Generic;

    public class ApplicationUserServiceModel
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public List<ReviewServiceModel> Reviews { get; set; }

        public List<OrderServiceModel> Orders { get; set; }
    }
}
