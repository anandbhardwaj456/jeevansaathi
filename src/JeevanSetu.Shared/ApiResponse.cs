namespace JeevanSetu.Shared
{
    public sealed class ApiResponse<T>
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }
        public string[] Errors { get; init; } = Array.Empty<string>();

        public static ApiResponse<T> SuccessResponse(T data, string message = "") => new() { Success = true, Data = data, Message = message };
        public static ApiResponse<T> FailureResponse(IEnumerable<string> errors, string message = "") => new() { Success = false, Errors = errors.ToArray(), Message = message };
    }
}
