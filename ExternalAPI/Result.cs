namespace ExternalAPI
{
    public sealed class Result<T>
    {
        private readonly T? _value;
        private readonly Error? _error;

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;

        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException(
                "Cannot access Value on failure");

        public Error Error => IsFailure
            ? _error!
            : throw new InvalidOperationException(
                "Cannot access Error on success");

        private Result(bool isSuccess, T? value, Error? error)
        {
            IsSuccess = isSuccess;
            _value = value;
            _error = error;
        }

        public static Result<T> Success(T value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return new Result<T>(true, value, null);
        }

        public static Result<T> Failure(Error error)
        {
            ArgumentNullException.ThrowIfNull(error);
            return new Result<T>(false, default, error);
        }
    }
}
