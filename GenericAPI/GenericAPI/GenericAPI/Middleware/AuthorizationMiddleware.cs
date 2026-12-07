using System.Security.Claims;

namespace GenericAPI.Middleware
{
    public class AuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly string[] Secrets = ["randomUserSecret", "targetUserSecret"];

        public AuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {

            if (!context.Request.Headers.TryGetValue("secret-key", out var secret) || !Secrets.Contains(secret.ToString()) )
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { ErrorMessage = "NOT AUTHORIZED IN MIDDLEWARE!" });

                return;
            }

            switch (secret)
            {
                case "randomUserSecret":
                    context.User.AddIdentity(new ClaimsIdentity("secret", "RandomUser123", "user"));
                    break;
                case "targetUserSecret":
                    context.User.AddIdentity(new ClaimsIdentity("secret", "TargetUser123", "admin"));
                    break;
            }

            await _next(context);
        }
    }
}
