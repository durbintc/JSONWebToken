using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Portal.Services;

namespace Portal.Filters
{
    public class AuthorizationFilter : IAuthorizationFilter
    {
        private readonly SecurityProvider securityProvider;

        public AuthorizationFilter(SecurityProvider securityProvider)
        {
            this.securityProvider = securityProvider;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue("Authorization", out var token))
            {
                //Changes context.Result to an UnauthorizedObjectResult warning
                context.Result = new UnauthorizedObjectResult(new { message = "Missing authorization header" });
                return;
            }

            var authorization = token.ToString();

            if (!authorization.StartsWith("Bearer "))  {
                //Changes context.Result to an UnauthorizedObjectResult warning
                context.Result = new UnauthorizedObjectResult(new { message = "Invalid authorization format" });
                return;
            }

            authorization = authorization[7..];

            if (!securityProvider.ValidateToken(authorization))
            {
                //Changes context.Result to an UnauthorizedObjectResult warning
                context.Result = new UnauthorizedObjectResult(new { message = "Invalid or expired token" });
                return;
            }

        }
    }
}
