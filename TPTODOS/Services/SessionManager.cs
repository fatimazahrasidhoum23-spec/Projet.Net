using System.Collections.Generic;
using System.Text.Json;
using TPTODOS.Controllers;
using TPTODOS.Manager;
using TPTODOS.Models;


namespace TPTODOS.Services
{
    public class SessionManager : ISessionManager
    {
        public void Add(string key, Object List, HttpContext context)
        {
            String chaine = JsonSerializer.Serialize(List);
            context.Session.SetString(key, chaine);//fonction accepte que string
        }

        public T Get<T>(string key, HttpContext context)
        {

            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");




        }
    }
}
   
        


  
     