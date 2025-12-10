
using TPTODOS.Enums;
using TPTODOS.ViewModels;
using TPTODOS.Models;

namespace Tpsession.Mappers
{
    public class TodoMapper


    {
        //static prq y pas des attributs
        public  static Todo GetTodoFromTodoADDVM(TodoaddVM vm)  //suitch des objets
        {
            Todo todo = new Todo();
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.DateLimite = vm.DateLimite; ;
            todo.State = vm.state;
            return todo;
        }
        public static TodoEditVM GetTodoEditVMFromTodo(Todo todo)
        {
            TodoEditVM vm = new TodoEditVM();
            vm.Id = todo.Id;
            vm.Libelle = todo.Libelle;
            vm.Description = todo.Description;
            vm.DateLimite = todo.DateLimite;
            vm.state = todo.State;
            return vm;
        }
        public static void UpdateTodoFromEditVM(Todo todo, TodoEditVM vm)
        {
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.DateLimite = vm.DateLimite;
            todo.State = vm.state;
            // On ne touche pas todo.Id
        }


    }
}
