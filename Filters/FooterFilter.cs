using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UCMS.Filters
{
    // Create a custom filter named FooterFilter.
    public class FooterFilter : IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Controller is Controller controller)
            {
                // Add a footer message to ViewData["FooterMessage"].
                // This message must appear on every Razor view.
                controller.ViewData["FooterMessage"] = "Conestoga College - UCMS © 2026 - Confidential Academic System";
            }

            // Log that the result is about to be rendered.
            Console.WriteLine($"[FooterFilter] Result is about to be rendered at {DateTime.Now}");
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            // Log that the view has finished rendering.
            // Log the final timestamp.
            Console.WriteLine($"[FooterFilter] View finished rendering at {DateTime.Now}");
        }
    }
}
