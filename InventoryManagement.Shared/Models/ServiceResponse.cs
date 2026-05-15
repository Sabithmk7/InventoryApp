using System.Collections.Generic;

namespace InventoryManagement.Shared.Models
{
    public class ServiceResponse<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public static ServiceResponse<T> SuccessResponse(T data, string? message = null, int statusCode = 200)
        {
            return new ServiceResponse<T> { Success = true, Data = data, Message = message, StatusCode = statusCode };
        }

        public static ServiceResponse<T> FailureResponse(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new ServiceResponse<T> { Success = false, Message = message, StatusCode = statusCode, Errors = errors ?? new List<string>() };
        }
    }

    public class ServiceResponse : ServiceResponse<object>
    {
        public static ServiceResponse SuccessResponse(string? message = null, int statusCode = 200)
        {
            return new ServiceResponse { Success = true, Message = message, StatusCode = statusCode };
        }

        public static ServiceResponse FailureResponse(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new ServiceResponse { Success = false, Message = message, StatusCode = statusCode, Errors = errors ?? new List<string>() };
        }
    }
}
