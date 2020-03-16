namespace TizianaTerenzi.WebAPI.Controllers
{
    using System;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Net.Http;
    using System.Security.Claims;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Options;
    using Microsoft.IdentityModel.Tokens;
    using Newtonsoft.Json;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.Account.FacebookModels;
    using TizianaTerenzi.WebAPI.Helpers;

    [AllowAnonymous]
    [Route("api/[controller]/[action]")]
    public class AccountController : ApiController
    {
        private readonly SignInManager<ApplicationUser> signInManager;

        private readonly UserManager<ApplicationUser> userManager;

        private readonly FacebookSettings facebookSettings;

        private readonly JwtSettings jwtSettings;

        private readonly IMapper mapper;

        private readonly HttpClient httpClient;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IOptions<FacebookSettings> facebookSettings,
            IOptions<JwtSettings> jwtSettings,
            IMapper mapper)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.facebookSettings = facebookSettings.Value;
            this.jwtSettings = jwtSettings.Value;
            this.mapper = mapper;
            this.httpClient = new HttpClient();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<object> Register([FromBody] RegisterBindingModel registerBindingModel)
        {
            var user = this.mapper.Map<ApplicationUser>(registerBindingModel);

            if (this.userManager.Users.Any(user => user.Email == registerBindingModel.Email))
            {
                //return BadRequest(new BadRequestViewModel
                //{
                //    Message = "This email is already taken. Please try with another one."
                //});
            }

            if (this.userManager.Users.Any(user => user.UserName == registerBindingModel.Username))
            {
                //return BadRequest(new BadRequestViewModel
                //{
                //    Message = "This username is already taken. Please try with another one."
                //});
            }

            var result = await this.userManager.CreateAsync(user, registerBindingModel.Password);

            if (result.Succeeded)
            {
                await this.signInManager.SignInAsync(user, false);

                return new AuthenticationViewModel
                {
                    Message = "You have successfully registered.",
                    Token = GenerateJwtToken(registerBindingModel.Email, user)
                };
            }

            //return BadRequest(new BadRequestViewModel
            //{
            //    Message = "Something went wrong. Check your form and try again."
            //});
            return "greshka";
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<object> Login([FromBody] LoginBindingModel loginBindingModel)
        {
            var userFromDb = await userManager.Users
                .SingleOrDefaultAsync(user => user.Email == loginBindingModel.Email);

            if (userFromDb == null)
            {
                return this.BadRequest("Incorrect email or password.");
            }

            var result = await this.signInManager.PasswordSignInAsync(userFromDb.UserName, loginBindingModel.Password, false, false);

            if (result.Succeeded)
            {
                return new AuthenticationViewModel
                {
                    Message = "You have successfully logged in.",
                    Token = GenerateJwtToken(loginBindingModel.Email, userFromDb)
                };
            }

            //return BadRequest(new BadRequestViewModel
            //{
            //    Message = "Incorrect email or password."
            //});
            return "greshka";
        }

        [Route("/api/account/login/external/facebook")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<object> FacebookLogin([FromBody] FacebookLoginBindingModel model)
        {
            var appAccessTokenResponse = await this.httpClient.GetStringAsync($"https://graph.facebook.com/oauth/access_token?client_id={this.facebookSettings.AppId}&client_secret={this.facebookSettings.AppSecret}&grant_type=client_credentials");

            var appAccessToken = JsonConvert.DeserializeObject<FacebookAppAccessToken>(appAccessTokenResponse);

            var userAccessTokenValidationResponse = await this.httpClient.GetStringAsync($"https://graph.facebook.com/debug_token?input_token={model.AccessToken}&access_token={appAccessToken.AccessToken}");
            var userAccessTokenValidation = JsonConvert.DeserializeObject<FacebookUserAccessTokenValidation>(userAccessTokenValidationResponse);

            if (!userAccessTokenValidation.Data.IsValid)
            {
                throw new Exception("Invalid Facebook Token.");
            }

            var userInfoResponse = await this.httpClient.GetStringAsync($"https://graph.facebook.com/me?fields=id,email,first_name,last_name,name,gender,locale,birthday,picture&access_token={model.AccessToken}");
            var userInfo = JsonConvert.DeserializeObject<FacebookUserData>(userInfoResponse);

            Random random = new Random();

            userInfo.Username = Regex.Match(userInfo.Email, @"(.*)@").Groups[1].Value + $"_{random.Next(0, 1000)}";

            if (userInfo.Email is null)
            {
                var userFullName = $"{userInfo.FirstName.ToLower()}{userInfo.LastName.ToLower()}";
                userInfo.Email = $"{userFullName}@facebook.com";

                if (!userManager.Users.Any(u => u.UserName == userFullName))
                {
                    userInfo.Username = userFullName;
                }
                else
                {
                    userInfo.Username = userInfo.Email;
                }
            }

            var user = await this.userManager.FindByEmailAsync(userInfo.Email);

            if (user is null)
            {
                user = this.mapper.Map<ApplicationUser>(userInfo);

                var result = await userManager.CreateAsync(user);

                if (!result.Succeeded)
                {
                    //return BadRequest(new BadRequestViewModel
                    //{
                    //    Message = "Something went wrong."
                    //});
                    return "greshka";
                }
            }

            return new AuthenticationViewModel
            {
                Message = "You have successfully logged in.",
                Token = GenerateJwtToken(user.Email, user)
            };
        }

        [Route("/api/account/login/external/google")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<object> GoogleLogin([FromBody] GoogleLoginBindingModel model)
        {
            var userByEmail = await this.userManager.FindByEmailAsync(model.EmailAddress);

            if (userByEmail == null)
            {
                Random random = new Random();

                var user = new ApplicationUser
                {
                    Id = model.UserId,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.EmailAddress,
                    UserName = Regex.Match(model.EmailAddress, @"(.*)@").Groups[1].Value + $"_{random.Next(0, 1000)}"
                };

                var result = await this.userManager.CreateAsync(user);

                if (!result.Succeeded)
                {
                    //return BadRequest(new BadRequestViewModel
                    //{
                    //    Message = "Something went wrong."
                    //});
                    return "Duplicated Username!";
                }

                return new AuthenticationViewModel
                {
                    Message = "You have successfully logged in.",
                    Token = GenerateJwtToken(user.Email, user)
                };
            }

            return "This email is already registered.";
        }

        private string GenerateJwtToken(string email, ApplicationUser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(this.jwtSettings.Secret);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Role,
                            this.userManager.IsInRoleAsync(user, "Administrator")
                                .GetAwaiter()
                                .GetResult() ? "Administrator" : "User")
                }),
                Expires = DateTime.UtcNow.AddMinutes(60),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}