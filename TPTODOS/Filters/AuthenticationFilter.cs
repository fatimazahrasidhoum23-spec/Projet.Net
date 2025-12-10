using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TPTODOS.Filters
{
    public class AuthenticationFilter : IActionFilter
    {
        // execute avant
        public void OnActionExecuting(ActionExecutingContext context)
        {
           
            var username = context.HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                // Rediriger vers la page de login
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }

        // execute apret
        public void OnActionExecuted(ActionExecutedContext context)
        {
           
        }
    }
}