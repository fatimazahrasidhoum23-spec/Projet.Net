using TPTODOS.Enums;
using TPTODOS.ViewModels;


namespace TPTODOS.Models
{
    public class Todo
    {
        public int Id { get; set; }              // ← Obligatoire pour CRUD
        public string Libelle { get; set; }//enrigistrement dans la session
        public string Description { get; set; }
        public DateTime DateLimite { get; set; }
        public state State { get; set; }


    }
}
