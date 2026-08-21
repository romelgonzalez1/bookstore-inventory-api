namespace bookstore_inventory_api.Helpers
{
    public class Result<T>
    {
        private readonly T? _value;
        private readonly Exception? _error;
        private readonly int? _statusCode;
        private readonly string? _message;
        private readonly bool _isSuccess;

        // Constructor privado para forzar el uso de los métodos estáticos
        private Result(T? value, Exception? error, int? statusCode, string? message, bool isSuccess)
        {
            _value = value;
            _error = error;
            _statusCode = statusCode;
            _message = message;
            _isSuccess = isSuccess;
        }

        public bool IsSuccess => _isSuccess;

        public T Value
        {
            get
            {
                if (IsSuccess)
                    return _value!;

                throw new InvalidOperationException("The value does not exist because the operation failed.");
            }
        }

        public Exception Error
        {
            get
            {
                if (!IsSuccess && _error != null)
                    return _error;

                throw new InvalidOperationException("The error does not exist because the operation succeeded.");
            }
        }

        public int? StatusCode => _statusCode;

        public string Message
        {
            get
            {
                if (_message != null)
                    return _message;

                throw new InvalidOperationException("The message does not exist.");
            }
        }

        public static Result<T> Success(T value, int statusCode = 200)
        {
            return new Result<T>(value, null, statusCode, null, true);
        }

        public static Result<T> Fail(Exception error, int errorCode, string message)
        {
            return new Result<T>(default, error, errorCode, message, false);
        }

        public static Result<T> Fail(int errorCode, string message)
        {
            return new Result<T>(default, new Exception(message), errorCode, message, false);
        }
    }
    
}
