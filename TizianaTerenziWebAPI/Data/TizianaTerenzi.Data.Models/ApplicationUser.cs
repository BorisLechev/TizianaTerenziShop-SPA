namespace TizianaTerenzi.Data.Models
{
    using Microsoft.AspNetCore.Identity;
    using System.Collections.Generic;

    public class ApplicationUser : IdentityUser
    {
        //public ApplicationUser()
        //{
        //    this.Reviews = new List<Review>();
        //    this.Orders = new List<Order>();
        //}

        public string FirstName { get; set; }

        public string LastName { get; set; }

        //public ICollection<Review> Reviews { get; set; }

        //public ICollection<Order> Orders { get; set; }
    }
}
