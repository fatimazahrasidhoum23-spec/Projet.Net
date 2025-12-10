using TPTODOS.Enums;

namespace TPTODOS.ViewModels
{
    public class TodoEditVM
    {

        public int Id { get; set; } 
        public string Libelle { get; set; }
        public string Description { get; set; }
        public DateTime DateLimite { get; set; }
        public state state { get; set; }
    }
}
