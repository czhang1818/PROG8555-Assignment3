using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace UCMS.Filters
{
    // Create a custom filter named GlobalExceptionFilter.
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            // Log the exception message and stack trace.
            Console.WriteLine($"[GlobalExceptionFilter] Exception: {context.Exception.Message}");
            Console.WriteLine($"[GlobalExceptionFilter] StackTrace: {context.Exception.StackTrace}");

            ITempDataDictionaryFactory factory = context.HttpContext.RequestServices.GetRequiredService<ITempDataDictionaryFactory>();
            ITempDataDictionary tempData = factory.GetTempData(context.HttpContext);

            // Store a user-friendly message in TempData["ErrorMessage"].
            tempData["ErrorMessage"] = "Something went wrong while processing your request. Please try again later.";

            // Redirect the user to /Home/Error.
            context.Result = new RedirectToActionResult("Error", "Home", null);

            // Set context.ExceptionHandled = true to stop the pipeline.
            context.ExceptionHandled = true;
        }
    }
}
