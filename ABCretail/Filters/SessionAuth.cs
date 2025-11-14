using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace ABCretail.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SessionAuth : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        
        public SessionAuth()
        {
            _roles = Array.Empty<string>();
        }

        
        // Restrict access to specific roles
        public SessionAuth(params string[] roles)
        {
            _roles = roles ?? Array.Empty<string>();
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;
            var session = httpContext.Session;

            var userId = session.GetInt32("UserId");
            var role = session.GetString("Role");

            // Not logged in
            if (userId == null)
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
                return;
            }

            // Check roles if specified
            if (_roles.Length > 0)
            {
                if (string.IsNullOrEmpty(role) || !_roles.Contains(role, StringComparer.OrdinalIgnoreCase))
                {
                    // Unauthorized - redirect to home
                    context.Result = new RedirectToActionResult("Index", "Home", null);
                }
            }
        }
    }
}
