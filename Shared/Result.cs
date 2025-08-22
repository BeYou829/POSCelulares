namespace POSCelulares.Shared
{
    public class Result
    {
        public bool Success { get; private set; }
        public string? Message { get; private set; }
        protected Result(bool success, string? message = null)
        {
            Success = success;
            Message = message;
        }
        public static Result Ok(string? message = null) => new Result(true, message);
        public static Result Failure(string message) => new Result(false, message);
    }

    public class Result<T> : Result
    {
        public T? Value { get; private set; }
        private Result(bool success, string? message, T? value)
            : base(success, message)
        {
            Value = value;
        }

        public static Result<T> Ok(T value, string? message = null) => new Result<T>(true, message, value);

        public static new Result<T> Failure(string message) => new Result<T>(false, message, default);
    }
}
