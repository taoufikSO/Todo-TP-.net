using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using todos1tp.Mappers;
using todos1tp.Models;
using todos1tp.Services;
using todos1tp.ViewModels;
using todos1tp.Filters;

namespace todos1tp.Controllers
{
    [ServiceFilter(typeof(AuthenticationFilter))] // Applique le filtre d'authentification
    public class TodosController : Controller
    {
        ISessionManagerService session;

        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }

        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;

            return View();
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(TodoAddVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }
























































































            else
            {
                list = session.Get<List<Todo>>("todos", HttpContext);
            }

            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            list.Add(todo);
            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }
    }
}