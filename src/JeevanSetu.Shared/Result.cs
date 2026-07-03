using System.Collections.Generic;

namespace JeevanSetu.Shared
{
    public sealed class Result<T>
    {
        public bool Succeeded { get; init; }
        public T? Data { get; init; }
        public IReadOnlyCollection<string> Errors { get; init; } = Array.Empty<string>();

        public static Result<T> Success(T data) => new() { Succeeded = true, Data = data };
        public static Result<T> Failure(IEnumerable<string> errors) => new() { Succeeded = false, Errors = errors.ToArray() };
        public static Result<T> Failure(string error) => new() { Succeeded = false, Errors = new[] { error } };
    }
}
