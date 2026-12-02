namespace E_Commerce.Application.Common
{
    public class Result
    {
        public bool Success { get; }
        public List<Error> Errors { get; }

        protected Result(bool isSuccess, List<Error>? errors = default)
        {
            Success = isSuccess;
            Errors = errors ?? [];
        }

        public static Result Ok() => new(true);

        public static Result Fail(Error error) => new(false, [error]);

        public static Result Fail(List<Error> errors) => new(false, errors);
    }

    public class Result<T> : Result
    {
        private T? _Value;
        public T Data =>
            _Value
            ?? throw new InvalidOperationException("Cannot Access The Value Of A Failed Result");

        private Result(bool isSuccess, T? value = default, List<Error>? errors = default)
            : base(isSuccess, errors)
        {
            _Value = value;
        }

        public static Result<T> Ok(T value) => new(true, value);

        public static new Result<T> Fail(Error error) => new(false, errors: [error]);

        public static new Result<T> Fail(List<Error> errors) => new(false, errors: errors);

        public static implicit operator Result<T>(T value) => Ok(value);

        public static implicit operator Result<T>(Error error) => Fail(error);

        public static implicit operator Result<T>(List<Error> errors) => Fail(errors);
    }
}
