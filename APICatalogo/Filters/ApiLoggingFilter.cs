using Microsoft.AspNetCore.Mvc.Filters;
namespace APICatalogo.Filters;
public sealed class ApiLoggingFilter(ILogger<ApiLoggingFilter> logger) : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context) =>
        logger.LogInformation("Iniciando {Action}", context.ActionDescriptor.DisplayName);
    public void OnActionExecuted(ActionExecutedContext context) =>
        logger.LogInformation("Finalizando {Action}", context.ActionDescriptor.DisplayName);
}
