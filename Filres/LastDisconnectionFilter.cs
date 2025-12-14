using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace todos1tp.Filters
{
    public class LastDisconnectionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)  
        {
            var controller = context.Controller as Controller;
            if (controller != null)
            {
                string? lastDisconnection = context.HttpContext.Request.Cookies["LastDisconnection"];

                controller.ViewBag.LastDisconnection = string.IsNullOrEmpty(lastDisconnection)
                    ? "Première connexion"
                    : lastDisconnection;
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)  
        {
            
        }
    }
}