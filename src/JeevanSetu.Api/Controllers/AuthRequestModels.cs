namespace JeevanSetu.Api.Controllers
{
    public sealed class RegisterRequest
    {
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string JeevanId { get; init; } = string.Empty;
    }

    public sealed class LoginRequest
    {
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }

    public sealed class AuthResponse
    {
        public string UserId { get; init; } = string.Empty;
    }

    public sealed class LoginResponse
    {
        public string Token { get; init; } = string.Empty;
        public string UserId { get; init; } = string.Empty;
    }
}
