using todos1tp.Models;
using todos1tp.ViewModels;

namespace todos1tp.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVm vm) {
         

           
         return new Todo
            {
                Libelle = vm.Libelle,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut,
                Description = vm.Description
            };
                
                
        }
        
    }
}
