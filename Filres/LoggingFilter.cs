using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using todos1tp.Services;

namespace todos1tp.Filters
{
    public class LoggingFilter : IActionFilter
    {
        private readonly ILoggingService _loggingService;

        public LoggingFilter(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public void OnActionExecuting(ActionExecutingContext context)  
        {
            string username = context.HttpContext.Session.GetString("Username") ?? "Anonymous";
            string controllerName = context.RouteData.Values["controller"]?.ToString() ?? "Unknown";
            string actionName = context.RouteData.Values["action"]?.ToString() ?? "Unknown";

            _loggingService.LogAction(username, controllerName, actionName);
        }

        public void OnActionExecuted(ActionExecutedContext context)  
        {
            
        }
    }
}