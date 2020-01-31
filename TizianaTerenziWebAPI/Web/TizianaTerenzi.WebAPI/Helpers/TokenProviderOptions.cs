namespace TizianaTerenzi.WebAPI.Helpers
{
    using Microsoft.IdentityModel.Tokens;
    using System;

    public class TokenProviderOptions
    {
        public string Path { get; set; }

        public string Issuer { get; set; } // dava token-a (moya localhost) gledai appsettings.json

        public string Audience { get; set; } // klienta (browser, postman), koito konsumira (poluchava) tokena gledai appsettings.json

        public TimeSpan Expiration { get; set; } = TimeSpan.FromMinutes(60);

        public SigningCredentials SingningCredentials { get; set; } // vrazkata Identity
    }
}
