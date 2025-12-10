using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text.Json;
using Tpsession.Mappers;
using TPTODOS.Filters;
using TPTODOS.Manager;
using TPTODOS.Models;
using TPTODOS.Services;
using TPTODOS.ViewModels;

namespace TPTODOS.Controllers
{
    [ServiceFilter(typeof(ThemeFilter))]
    [ServiceFilter(typeof(LoggingFilter))]
    [ServiceFilter(typeof(AuthenticationFilter))]
    public class TodosController : Controller
    {
       

        ISessionManager session;//couplage faible 
        public TodosController(ISessionManager session) //constructeur
        {
            this.session = session;
        }
        
        public ActionResult Index()
        {
            List<Todo> List = session.Get<List<Todo>>("Todos", HttpContext);
           // ViewBag.Count = List.Count;
                return View(List);
        }
        public ActionResult Add()
        {
            return View();
        }
          [HttpPost]
        public ActionResult Add(TodoaddVM vm )
        { if (!ModelState.IsValid)
            {
                return View();
            }

            List<Todo> List;
            if (HttpContext.Session.GetString("Todos") == null)

            { List = new List<Todo>(); }

            else
            {
                //jai deja todos dans la list
                // List = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("Todos"));
                List = session.Get<List<Todo>>("Todos", HttpContext);
            }
           
            // TodoMapper mapper = new TodoMapper(); //instance dune class tanque il est static pas besion 
            Todo todo = TodoMapper.GetTodoFromTodoADDVM(vm);//fait appel a la fonction avec le nom de class

            todo.Id = List.Any() ? List.Max(t => t.Id) + 1 : 1; //pour un id auto incremente

            List.Add(todo);
            session.Add("Todos",List,HttpContext);
            return RedirectToAction(nameof(Index));//headerlocation
         }

        [HttpGet]//pour afficher formulaire
        public ActionResult Edit(int id)
        {  //la recuperation de la list
            List<Todo> list = session.Get<List<Todo>>("Todos", HttpContext);

            if (list == null)
            {
                return RedirectToAction(nameof(Index));
            }

            // Chercher todo par id
            Todo todo = list.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                return NotFound();
            }
            TodoEditVM vm = TodoMapper.GetTodoEditVMFromTodo(todo);

            return View(vm);
        }

        [HttpPost]//pour enregistrement
        public ActionResult Edit(int id, TodoEditVM vm)
        {

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (id != vm.Id)
            {
                return RedirectToAction(nameof(Index));
            }

            List<Todo> list = session.Get<List<Todo>>("Todos", HttpContext);

            if (list == null)
            {
                return RedirectToAction(nameof(Index));
            }

            Todo todo = list.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                return NotFound();
            }
            TodoMapper.UpdateTodoFromEditVM(todo, vm);


            session.Add("Todos", list, HttpContext);
            return RedirectToAction(nameof(Index));
        }

            // suppression
            [HttpGet]
            public ActionResult Delete(int id)
            {
                
                List<Todo> list = session.Get<List<Todo>>("Todos", HttpContext);

                if (list == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                Todo todo = list.FirstOrDefault(t => t.Id == id);

                if (todo == null)
                {
                    return NotFound();
                }
               
                return View(todo);
            }

          
            [HttpPost, ActionName("Delete")]
            public ActionResult DeleteConfirmed(int id) { 
            
                List<Todo> list = session.Get<List<Todo>>("Todos", HttpContext);

                if (list == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                //  Chercher todo 
                Todo todo = list.FirstOrDefault(t => t.Id == id);
                if (todo != null)
                {
                list.Remove(todo); //pour supprimer todo 
                    session.Add("Todos", list, HttpContext);//modifier list
                }

                return RedirectToAction(nameof(Index));
            
             }
     
               
        
    }

}

        