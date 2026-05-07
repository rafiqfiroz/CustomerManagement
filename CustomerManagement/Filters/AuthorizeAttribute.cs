using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using CustomerManagement.Services;
using EcommercePlatform.Services;

namespace CustomerManagement.Filters
{
    public class AuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string _role;

        public AuthorizeAttribute(string role = null)
        {
            _role = role;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var authService = context.HttpContext.RequestServices.GetService<IAuthService>();

            if (authService == null || !authService.IsAuthenticated())
            {
                context.Result = new RedirectToActionResult("Login", "Auth", new { returnUrl = context.HttpContext.Request.Path });
                return;
            }

            if (!string.IsNullOrEmpty(_role) && _role == "Admin" && !authService.IsAdmin())
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Auth", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}