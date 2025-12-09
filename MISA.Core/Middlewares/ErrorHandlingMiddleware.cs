using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.Core.Exceptions;
using System.Text.Json;

namespace MISA.Core.Middlewares
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Middleware xử lý exception toàn cục cho ứng dụng.
    ///              Bắt tất cả các exception được ném từ các layer khác nhau và trả về response lỗi đơn nhất.
    ///              Hỗ trợ xử lý CustomValidationException, CustomApiException và các exception khác.
    /// </summary>
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo ErrorHandlingMiddleware
        /// </summary>
        /// <param name="next">RequestDelegate cho middleware tiếp theo</param>
        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Xử lý request và bắt exception nếu có
        /// </summary>
        /// <param name="context">HttpContext của request hiện tại</param>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Xử lý exception và trả về response lỗi tương ứng
        /// </summary>
        /// <param name="context">HttpContext của request hiện tại</param>
        /// <param name="exception">Exception được bắt</param>
        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // Xử lý CustomValidationException (validation failed)
            if (exception is CustomValidationException ve)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                var validationProblem = new
                {
                    title = "Lỗi xác minh dữ liệu",
                    status = StatusCodes.Status400BadRequest,
                    errors = ve.Errors
                };

                var json = JsonSerializer.Serialize(validationProblem, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                await context.Response.WriteAsync(json);
                return; 
            }

            // Xử lý exception mặc định (CustomApiException hoặc exception khác)
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Lỗi từ server",
                Detail = "Đã xảy ra lỗi nào đó",
                Instance = context.Request.Path
            };

            if (exception is CustomApiExeption apiEx)
            {
                problem.Status = apiEx.StatusCode;
                problem.Title = apiEx.ErrorCode ?? "Lỗi";
                problem.Detail = apiEx.Message ?? "Lỗi";
            }

            context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;

            var problemJson = JsonSerializer.Serialize(problem, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(problemJson);
        }
    }
}
