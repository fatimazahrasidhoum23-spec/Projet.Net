using Microsoft.AspNetCore.Mvc.Filters;

namespace TPTODOS.Filters
{
    public class ThemeFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Récupérer le thème depuis le cookie
            var theme = context.HttpContext.Request.Cookies["Theme"];

            // Si pas de cookie, utiliser le thème par défaut
            if (string.IsNullOrEmpty(theme))
            {
                theme = "light"; // Thème par défaut

                // Créer le cookie
                context.HttpContext.Response.Cookies.Append("Theme", theme, new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddDays(30) // Cookie valide 30 jours
                });
            }

            // Envoyer le thème à la vue via ViewBag
            context.HttpContext.Items["Theme"] = theme;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Rien à faire
        }
    }
}