namespace ClientServer.MVC.Models
{
    public class ResponseBase<T> where T : class
    {
        public T? Data { get; set; }
        public bool IsSuccess { get; set; }
        public string? Message { get; set; } = string.Empty;

        private ResponseBase(T? data, bool isSuccess, string? message = null)
        {
            Data = data;
            IsSuccess = isSuccess;
            Message = message;
        }

        private ResponseBase(string message)
        {
            Data = null;
            IsSuccess = false;
            Message = message;
        }

        public static class Responses
        {
            public static ResponseBase<T> HasSuccess(T data)
            {
                return new ResponseBase<T>(data, true);
            }

            public static ResponseBase<T> HasSuccess(T data, string message)
            {
                return new ResponseBase<T>(data, true, message);
            }

            public static ResponseBase<T> HasError(string message)
            {
                return new ResponseBase<T>(message);
            }
        }
    }
}
