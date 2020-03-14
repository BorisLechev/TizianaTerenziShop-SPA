namespace TizianaTerenzi.Web.ViewModels.Account.FacebookModels
{
    using Newtonsoft.Json;

    public class FacebookUserData
    {
        public string Id { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        public string Username { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }
    }
}
