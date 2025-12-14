using System.ComponentModel.DataAnnotations;
using todos1tp.Enums;
namespace todos1tp.Models
{
    public class Todo
    {
      
        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }
   
        public DateTime DateLimite { get; set; }

        public State Statut { get; set; }
    }
}
