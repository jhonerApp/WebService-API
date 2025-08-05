using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;

namespace YourProject.Filters
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
         public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(kvp =>
                        kvp.Value?.Errors.Count > 0 &&
                        !string.Equals(kvp.Key, "query", StringComparison.OrdinalIgnoreCase) && // ❌ exclude 'query'
                        !string.IsNullOrWhiteSpace(kvp.Key) // ❌ exclude empty keys
                    )
                    .ToDictionary(
                        kvp =>
                        {
                            var key = kvp.Key;

                            // Remove known prefixes
                            foreach (var prefix in new[] { "$.", "model.", "query." })
                            {
                                if (key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                                {
                                    key = key.Substring(prefix.Length);
                                    break;
                                }
                            }

                            // Capitalize the first letter
                            if (!string.IsNullOrWhiteSpace(key))
                                key = char.ToUpper(key[0]) + key.Substring(1);

                            return key;
                        },
                        kvp => kvp.Value!.Errors.Select(e =>
                        {
                            var msg = e.ErrorMessage;

                            // Friendly messages based on type
                            if (msg.Contains("System.Int32"))
                                return "The field must be a number.";
                            if (msg.Contains("System.String"))
                                return "The field must be a string.";
                            if (msg.Contains("System.Boolean"))
                                return "The field must be true or false.";
                            if (msg.Contains("System.DateTime"))
                                return "The field must be a valid date.";
                            if (msg.Contains("System.Guid"))
                                return "The field must be a valid GUID.";
                            if (msg.Contains("System.Decimal") || msg.Contains("System.Double") || msg.Contains("System.Single"))
                                return "The field must be a decimal number.";

                            return string.IsNullOrWhiteSpace(msg) ? "Invalid value." : msg;
                        }).ToArray()
                    );

                context.Result = new BadRequestObjectResult(new
                {
                    message = "Validation failed",
                    errors
                });
            }
        }

    }
}
