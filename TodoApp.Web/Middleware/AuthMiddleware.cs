using System.Security.Claims;
using TodoApp.Data.Entities;
using TodoApp.Web.Services;

namespace TodoApp.Web.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAuthService authService)
        {
            var session = context.Session;
            var userId = session.GetInt32("UserId");

            if (userId.HasValue)
            {
                var user = await authService.GetUserByIdAsync(userId.Value);
                if (user != null && user.IsActive)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim("FullName", user.FullName)
                    };

                    // Add role claims
                    var userRoles = await authService.GetUserRolesAsync(user.Id);
                    foreach (var role in userRoles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }

                    var identity = new ClaimsIdentity(claims, "CustomAuth");
                    context.User = new ClaimsPrincipal(identity);
                }
                else
                {
                    // Clear invalid session
                    session.Clear();
                }
            }

            await _next(context);
        }
    }

    public static class AuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomAuth(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthMiddleware>();
        }
    }
}

