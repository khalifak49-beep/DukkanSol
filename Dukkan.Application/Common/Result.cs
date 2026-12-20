namespace Dukkan.Application.Common
{
    public enum ErrorType
    {
        NotFound,   // 404
        Validation, // 400
        Conflict,   // 409
        Forbidden   // 403
    }

    public record Error(ErrorType Type, string Message)
    {
        public static Error NotFound(string message) => new(ErrorType.NotFound, message);
        public static Error Validation(string message) => new(ErrorType.Validation, message);
        public static Error Conflict(string message) => new(ErrorType.Conflict, message);
        public static Error Forbidden(string message) => new(ErrorType.Forbidden, message);
    }

    // Result of an operation that returns no data
    public class Result
    {
        public bool Succeeded => Error is null;
        public Error? Error { get; }

        protected Result(Error? error) => Error = error;

        public static Result Success() => new(null);

        // Lets a service write: return Error.NotFound("...");
        public static implicit operator Result(Error error) => new(error);
    }

    // Result of an operation that returns data
    public class Result<T> : Result
    {
        public T? Data { get; }

        private Result(T? data, Error? error) : base(error) => Data = data;

        // Lets a service write: return dto;  or  return Error.Conflict("...");
        public static implicit operator Result<T>(T data) => new(data, null);
        public static implicit operator Result<T>(Error error) => new(default, error);
    }
}
