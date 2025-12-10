using System.ComponentModel.DataAnnotations;
using TPTODOS.Enums;

namespace TPTODOS.ViewModels
{
    public class TodoaddVM
    {
        [Required]
        public string Description { get; set; }
        [Required]
        public string  Libelle { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        [Required]
        public state state { get; set; }
    }
}
