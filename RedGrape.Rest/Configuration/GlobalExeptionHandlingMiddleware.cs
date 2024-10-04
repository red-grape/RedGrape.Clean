using RedGrape.Domain.ProjectName.Exceptions;
using System.Text.Json;
using System;

namespace RedGrape.Rest.Configuration
{
    public class GlobalExeptionHandlingMiddleware : IMiddleware
    {
        private readonly ILogger<GlobalExeptionHandlingMiddleware> logger;

        public GlobalExeptionHandlingMiddleware(ILogger<GlobalExeptionHandlingMiddleware> logger)
        {
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch(DomainBaseExeption exp)
            {

                var responseErrorMessage = new ResponseErrorData()
                {
                    Guid = Guid.NewGuid(),
                    ErrorCode = exp.ErrorCode,
                    Message = exp.Message,
                };

                string json = JsonSerializer.Serialize(responseErrorMessage);
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(json);


                LogErrorData logErrorData = new LogErrorData()
                {
                    Guid = responseErrorMessage.Guid,
                    ErrorCode = responseErrorMessage.ErrorCode, 
                    Message = responseErrorMessage.Message,
                    Exception = exp
                };
                logger.LogError("{@Error}", logErrorData);
                
            }
            catch (Exception exp)
            {

                var responseErrorMessage = new ResponseErrorData()
                {
                    Guid = Guid.NewGuid(),
                    ErrorCode = (int)DomainErrorCode.unknown,
                    Message = exp.Message,
                };

                string json = JsonSerializer.Serialize(responseErrorMessage);
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(json);

                LogErrorData logErrorData = new LogErrorData()
                {
                    Guid = responseErrorMessage.Guid,
                    ErrorCode = responseErrorMessage.ErrorCode,
                    Message = responseErrorMessage.Message,
                    Exception = exp
                };
                logger.LogError("{@Error}", logErrorData);
            }
        }
    }
}
