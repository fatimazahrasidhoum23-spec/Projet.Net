using Microsoft.AspNetCore.Mvc.Filters;

namespace TPTODOS.Filters
{
    public class LoggingFilter : IActionFilter
    {
        private readonly string _logFilePath = "logs.txt";

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Récupérer les informations
            var date = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            var username = context.HttpContext.Session.GetString("Username") ?? "Anonyme";
            var controller = context.RouteData.Values["controller"];
            var action = context.RouteData.Values["action"];

            // Créer la ligne de log
            var logLine = $"{date} | {username} | {controller} | {action}\n";

            // Écrire dans le fichier
            File.AppendAllText(_logFilePath, logLine);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Rien à faire
        }
    }
}