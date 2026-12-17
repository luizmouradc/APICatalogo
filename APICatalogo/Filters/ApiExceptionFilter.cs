using APICatalogo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace APICatalogo.Filters;
public sealed class ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        logger.LogError(context.Exception, "Exceção não tratada na action");
        context.Result = new ObjectResult(new ErrorDetails(500, "Ocorreu um erro interno no servidor."))
        { StatusCode = 500 };
        context.ExceptionHandled = true;
    }
}
