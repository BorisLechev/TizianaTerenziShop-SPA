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
                Email = "mimi@abv.bg",
                Username = "mimi",
                FirstName = "Maria",
                LastName = "Kisheva",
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
            Assert.NotEmpty(authObj.Token);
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

            //Assert.Equal("This email is already taken. Please try with another one.", badRequestObj.Message);
            Assert.Equal(400, badRequestObj.Status);
        }

        [Fact]
        public async Task RegisterMethodShouldFailWhenTryingToRegisterWithAlreadyExistingUsername()
        {
            var client = this.factory.CreateClient();

            var registerBindingModel = new RegisterBindingModel
            {
                Email = "hasan@abv.bg",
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

            //Assert.Equal("This username is already taken. Please try with another one.", badRequestObj.Message);
            Assert.Equal(400, badRequestObj.Status);
        }

        [Theory]
        [InlineData(null, "john", "John", "Smith", "123_User", "123_User")]
        [InlineData("john@gmail.com", "j", "John", "Smith", "123_User", "123_User")]
        [InlineData("john@gmail.com", "@john", "John", "Smith", "123_User", "123_User")]
        [InlineData("john@gmail.com", "john", "John", "Smith", "123_User", "1234User")]
        public async Task RegisterMethodShouldFailWithInvalidParameter(string email, string username, string firstName, string lastName, string password, string confirmPassword)
        {
            var client = this.factory.CreateClient();

            var registerBindingModel = new RegisterBindingModel
            {
                Email = email,
                Username = username,
                FirstName = firstName,
                LastName = lastName,
                Password = password,
                ConfirmPassword = confirmPassword
            };

            var stringContent = new StringContent(
                JsonConvert.SerializeObject(registerBindingModel),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync("/api/account/register", stringContent);

            var content = await response.Content.ReadAsStringAsync();
            var problemDetails = JsonConvert.DeserializeObject<BadRequestViewModel>(content);

            Assert.Equal("One or more validation errors occurred.", problemDetails.Title);
            Assert.Equal(400, problemDetails.Status);
        }

        [Fact]
        public async Task LoginMethodShouldLoginUserSuccessfully()
        {
            var client = this.factory.CreateClient();

            var loginInputModel = new LoginBindingModel
            {
                Email = "mimi@abv.bg",
                Password = "123_User"
            };

            var stringContent = new StringContent(
                JsonConvert.SerializeObject(loginInputModel),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync("/api/account/login", stringContent);

            var content = await response.Content.ReadAsStringAsync();
            var authObj = JsonConvert.DeserializeObject<AuthenticationViewModel>(content);

            response.EnsureSuccessStatusCode();

            Assert.Equal("You have successfully logged in.", authObj.Message);
            Assert.NotNull(authObj.Token);
            Assert.NotEmpty(authObj.Token);
        }

        [Theory]
        [InlineData("Password", "123User4")]
        public async Task LoginMethodShouldFailWithInvalidParameter(string invalidParamType, string invalidParamData)
        {
            var client = this.factory.CreateClient();

            var loginBindingModel = new LoginBindingModel();

            if (invalidParamType.Equals("Email"))
            {
                loginBindingModel.Email = invalidParamData;
                loginBindingModel.Password = "123_User";
            }
            else if (invalidParamType.Equals("Password"))
            {
                loginBindingModel.Email = "filip@abv.bg";
                loginBindingModel.Password = invalidParamData;
            }

            var stringContent = new StringContent(
                JsonConvert.SerializeObject(loginBindingModel),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync("/api/account/login", stringContent);

            var content = await response.Content.ReadAsStringAsync();
            var badRequestObj = JsonConvert.DeserializeObject<BadRequestViewModel>(content);

            //Assert.Equal("Incorrect email or password.", badRequestObj.Message);
            Assert.Equal(400, badRequestObj.Status);
        }
    }
}
