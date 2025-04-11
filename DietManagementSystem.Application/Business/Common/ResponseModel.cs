namespace DietManagementSystem.Application.Business.Common
{
    public class ResponseModel<T>
    {
        public T Data { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
        public string? ErrorCode { get; set; }

        public ResponseModel(T data, string message = "", bool success = true)
        {
            Data = data;
            Message = message;
            Success = success;
        }

        public ResponseModel(string message, bool success = false, string? errorCode = null)
        {
            Message = message;
            Success = success;
            ErrorCode = errorCode;
        }
    }
}