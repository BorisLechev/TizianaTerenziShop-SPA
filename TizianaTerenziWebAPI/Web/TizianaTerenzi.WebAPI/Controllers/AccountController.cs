namespace TizianaTerenzi.WebAPI.Controllers
{
    using System;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Security.Claims;
    using System.Text;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Options;
    using Microsoft.IdentityModel.Tokens;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.WebAPI.Helpers;

    [AllowAnonymous]
    [Route("api/[controller]/[action]")]
    public class AccountController : ApiController
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly UserManager<ApplicationUser> _userManager;

        private readonly JwtSettings _jwtSettings;

        private readonly IMapper _mapper;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IOptions<JwtSettings> jwtSettings,
            IMapper mapper)
        {
            this._signInManager = signInManager;
            this._userManager = userManager;
            this._jwtSettings = jwtSettings.Value;
            this._mapper = mapper;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<object> Register([FromBody] RegisterBindingModel registerBindingModel)
        {
            var user = this._mapper.Map<ApplicationUser>(registerBindingModel);

            if (this._userManager.Users.Any(user => user.Email == registerBindingModel.Email))
            {
                //return BadRequest(new BadRequestViewModel
                //{
                //    Message = "This email is already taken. Please try with another one."
                //});
            }

            if (this._userManager.Users.Any(user => user.UserName == registerBindingModel.Username))
            {
                //return BadRequest(new BadRequestViewModel
                //{
                //    Message = "This username is already taken. Please try with another one."
                //});
            }

            var result = await this._userManager.CreateAsync(user, registerBindingModel.Password);

            if (result.Succeeded)
            {
                await this._signInManager.SignInAsync(user, false);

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
            var userFromDb = await _userManager.Users
                .SingleOrDefaultAsync(user => user.Email == loginBindingModel.Email);

            if (userFromDb == null)
            {
                return this.BadRequest("Incorrect email or password.");
            }

            var result = await this._signInManager.PasswordSignInAsync(userFromDb.UserName, loginBindingModel.Password, false, false);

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

        private string GenerateJwtToken(string email, ApplicationUser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(this._jwtSettings.Secret);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Role,
                            this._userManager.IsInRoleAsync(user, "Administrator")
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