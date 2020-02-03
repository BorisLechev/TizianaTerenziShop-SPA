namespace TizianaTerenzi.Tests
{
    using Newtonsoft.Json;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using TizianaTerenzi.Tests.Helpers;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;
    using Xunit;

    public class AccountControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory factory;

        public AccountControllerTests(CustomWebApplicationFactory factory)
        {
            this.factory = factory;
        }

        [Fact]
        public async Task RegisterMethodShouldRegisterUserSuccessfully()
        {
            var client = this.factory.CreateClient();
            var registerBindingModel = new RegisterBindingModel
            {
                Email = "pesho@abv.bg",
                Username = "Pesho",
                FirstName = "Petar",
                LastName = "Dimitrov",
                Password = "123_User",
                ConfirmPassword = "123_User"
            };

            var stringContent = new StringContent(
                JsonConvert.SerializeObject(registerBindingModel),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync("/api/account/register", stringContent);

            var content = await response.Content.ReadAsStringAsync();
            var authObj = JsonConvert.DeserializeObject<AuthenticationViewModel>(content);

            response.EnsureSuccessStatusCode();

            Assert.Equal("You have successfully registered.", authObj.Message);
            Assert.NotNull(authObj.Token);
            Assert.Equal(267, authObj.Token.Length);
        }

        [Fact]
        public async Task RegisterMethodShouldFailWhenTryingToRegisterWithAlreadyExistingEmail()
        {
            var client = this.factory.CreateClient();
            var registerBindingModel = new RegisterBindingModel
            {
                Email = "pesho@abv.bg",
                Username = "pepi",
                FirstName = "Pepi",
                LastName = "Ivanov",
                Password = "123_User",
                ConfirmPassword = "123_User"
            };

            var stringContent = new StringContent(
                JsonConvert.SerializeObject(registerBindingModel),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync("/api/account/register", stringContent);

            var content = await response.Content.ReadAsStringAsync();
            var badRequestObj = JsonConvert.DeserializeObject<BadRequestViewModel>(content);

            Assert.Equal("This email is already taken. Please try with another one.", badRequestObj.Message);
            Assert.Equal(400, badRequestObj.Status);
        }
    }
}
