using Microsoft.AspNetCore.Mvc;

namespace TPTODOS.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "1234")
            {
                HttpContext.Session.SetString("Username", username);
                return RedirectToAction("Index", "Todos");
            }
        
            ViewBag.Error = "Nom d'utilisateur ou mot de passe incorrect";
            return View();
        }

        public ActionResult Logout()
        {
            // Supprimer la session
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        public ActionResult ChangeTheme(string theme)
        {
            // Sauvegarder le theme dans un cookie
            Response.Cookies.Append("Theme", theme, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30)
            });

          
            return Redirect(Request.Headers["Referer"].ToString());
        }


    }
}