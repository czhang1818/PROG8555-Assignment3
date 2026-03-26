using Microsoft.AspNetCore.Mvc.Filters;

namespace UCMS.Filters
{
    // Create a custom filter named ActivityLogFilter.
    public class ActivityLogFilter : Attribute, IActionFilter
    {
        private const string StartTimeKey = "StartTime";

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Log the current username (or "Guest" if not logged in).
            string username = context.HttpContext.User.Identity?.IsAuthenticated == true
                ? context.HttpContext.User.Identity.Name ?? "Guest"
                : "Guest";

            // Log the controller name and action name.
            string controller = context.RouteData.Values["controller"]?.ToString() ?? "Unknown";
            string action = context.RouteData.Values["action"]?.ToString() ?? "Unknown";

            // Store the start time in HttpContext.Items to calculate duration later.
            DateTime startTime = DateTime.Now;
            context.HttpContext.Items[StartTimeKey] = startTime;

            Console.WriteLine($"[ActivityLog] User: {username} | Controller: {controller} | Action: {action} | Started: {startTime}");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.HttpContext.Items[StartTimeKey] is DateTime startTime)
            {
                // Calculate execution duration.
                TimeSpan duration = DateTime.Now - startTime;

                // Log whether the action executed successfully.
                bool success = context.Exception == null;

                // Log how long the action took.
                Console.WriteLine($"[ActivityLog] Completed in {duration.TotalMilliseconds}ms | Success: {success}");
            }
        }
    }
}
