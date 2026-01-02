using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;

namespace Portal.Services
{
    public class SecurityProvider
    {
        //Stores a Private key across sessions
        private const string RSA_PRIVATE_KEY = "<RSAKeyValue><Modulus>tVAQLJaT3GrN7Iv2WZgAy24sUUlS/Gn/QKp1LKwzgCpk4xrd4Ph9x+t43SluUfWFoCDk0Kg0fP4aXyJz1Ags+JegP52gpVYj6DV0b9VKj4ec685LpKUtkR87OpaIZTHw0rpPcCXn6d1TqfjUuIbEssP1BH1ZIed9cYKmTY6XQS5AyX1/u/37XtchogP8R9uHKSNKrE0PlZixc9jRM+Aw55zP5GkwniHUwAYKB3ujnJb43z0MRkUiHprdv8tY1wRQqEB08WHv7dw8cobpskiFRmrOBaDZi4h6TZodiZgcsKdGQlRAbR/SuxHwOqCigIuWy/NrOPkGI2rZl+6XL/i8wQ==</Modulus><Exponent>AQAB</Exponent><P>x42/45EzcTWfxu96ld/HOltfoN5ynATtc8Ni37BAo+BQGVdEYlTngkK5f/RuB0UyvvIii0FyxXx9rA27yWQ1iAgIZRCbqcdAfIKhOyrqSXsd7TcoHbClMNWuUNVC6dEFeKt/zdjCFwS2pYBwIiL+snz9Qn3LZB/6FR5S9BFoo4s=</P><Q>6JlvCohLrODIZ4KiJAj9kBKd7yjUPmE3zuxEPpJuAkj81RtL2pwpO0FfdUI1eKdbpzXPLuMcv3SdrzH9IdLM/4Xg6GnU5d4nN3usHfwRGnxYzc78ZYqml6C27fWojgf38tkQg45IbF7vP7oI7AycIQZ+D573holJXFzFuRzcOmM=</Q><DP>NwSw9DgzW7IyNDIQtUO2dTN+ISdTqAp/wVwMZan9mHEfBG2YEBhin/pvlIS61UxR2m198rD/yM0zBP3gWX1EeRXl4p96m4uxDuMhOuPxJoNIU//SEqWCVf2ECwtRYI/dl1CJcyKhGKGXDfhkcjT9zg5B8VQngJqEY9AxhNNL61M=</DP><DQ>Nvj0Xnfh8sTZeGVObtfVHbTYsMpkhy2w4+3BH0y6RT38y1z9K3iW4hNMPUldm9tp9PXptnoktDcagWp+Gf1ZR9bbVfKVR5KekCVhg2CspibXUiTmUBVZ1CI+ubTClnbZqgKVPZJmGX7CarxMGYXNbJy9NHHsrFZMCVE/xcVFY2M=</DQ><InverseQ>jVVAsAWFtnhOGNPTkXZuFuadZcXq/2Pfc8tEBGVAT/IjntED3cdU/cCCB50l3Ej5kDRSZybJL1g2XYbHImSjcl/JiiJedMh+LaV0E+oydmX/PvbdfnJUA/lcPzh4Cz9vDhVb2UhLkAQNtKjz40oOJNjNdHCNhCsZQ7qqRH8XV0U=</InverseQ><D>aImi6bJfyiQiWpJQFVQYkTISh0N5f2M18njVWk5m2yyWQoLJDt721n+jjhBHNSYUR0Dv7IYuzSpM1jEtC0EzfJkfoc4mQ22pAkdfvOMDPEH6bdLhtiouXY/ePGdyeLYUncsh5g1U63fatxNqwoGhg1iMOmxzKaMopnunmuvttXwWYB5gxYnT1+FwgVwa3mxjoJueQ2uS2qr5YFEvVPU1g4jW+ScXR9+kv75v1AHqgaJPxTK+RgVKfGMaQPFfF3QwGOnLLT76PoxB6JEQD+EGpVkAYyGzOkvkVap8Cv/LgzTBk8wWUjGTL1px9ULcttY6IdxszeE8cm+qDYYgh57HiQ==</D></RSAKeyValue>";
        private readonly RSA rsa;
        Random random = new Random();

        //Stores both issuers and audiences
        private static readonly string[] ValidIssuers = new[]
        {
            "www.webprogramming.com",
            "www.tokensareneat.com"
        };

        private static readonly string[] ValidAudiences = new[]
        {
            "www.bethel.edu",
            "www.ilovetokens.com"
        };

        public SecurityProvider()
        {
            rsa = RSA.Create();
            rsa.FromXmlString(RSA_PRIVATE_KEY);
        }

        //Gets new token
        public string GetToken(List<Claim> claims)
        {
            var handler = new JwtSecurityTokenHandler();

            var issuer = ValidIssuers[random.Next(ValidIssuers.Length)];
            var audience = ValidAudiences[random.Next(ValidAudiences.Length)];

            var credentials = new SigningCredentials(new RsaSecurityKey(rsa.ExportParameters(true)), SecurityAlgorithms.RsaSha256);
            var token = new JwtSecurityToken(issuer, audience, claims, 
                DateTime.UtcNow.Subtract(TimeSpan.FromMinutes(15)), DateTime.UtcNow.AddDays(1), credentials);

            return handler.WriteToken(token);
        }

        //Makes sure token is valid
        public bool ValidateToken(string token)
        {
            var validationParameters = new TokenValidationParameters()
            {
                ValidIssuers = ValidIssuers,
                ValidAudiences = ValidAudiences,
                IssuerSigningKey = new RsaSecurityKey(rsa.ExportParameters(false))
            };

            var handler = new JwtSecurityTokenHandler();

            try
            {
                handler.ValidateToken(token, validationParameters, out var validatedToken);
            }
            catch
            {
                return false;
            }

            return true;
        }
    }
}
