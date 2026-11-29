namespace Application.Features.Auth
{
    public sealed record RegisterStudentRequest(
        string Username, string FirstName, string LastName, string Email,
        string? PhoneNumber, string Password, string University, string Major);
}
