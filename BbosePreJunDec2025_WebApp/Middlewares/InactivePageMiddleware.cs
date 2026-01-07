using BbosePreJunDec2025_WebApp.EntityModels;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BbosePreJunDec2025_WebApp.Middlewares
{
    public class InactivePageMiddleware
    {

        private readonly RequestDelegate _next;

        public InactivePageMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context, Bbose_PreDatabase dbContext)
        {
            var path = context.Request.Path.Value?.ToLower();
            var userRoleId = context.User.FindFirstValue("RoleId");
           

            // If not logged in or no role, allow request
            if (string.IsNullOrEmpty(userRoleId) || string.IsNullOrEmpty(path))
            {
                await _next(context);
                return;
            }

            int roleId = int.TryParse(userRoleId, out int parsedId) ? parsedId : 0;

            // Check in DB if the page is disabled for this role
            var isDisabled = await dbContext.InactivePageMsts
                .AnyAsync(p => p.IsDisabled == true &&
                               p.FkRoleId == roleId &&
                               p.PageUrl != null &&
                               path.Contains(p.PageUrl.ToLower()));

            if (isDisabled)
            {
                context.Items["AccessDeniedMessage"] = "You do not have rights to access this page.";
                //context.Response.Redirect("/error/exception");
                context.Response.Redirect("bbose25/error/exception?msg=accessdenied");
                return;
            }
            else
            {
                await _next(context);
            }
        }
    }
}
