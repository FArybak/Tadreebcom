namespace Application.Features.Students
{
    public sealed record StudentProfileDto(
        string Username, string FirstName, string LastName, string Email,
        string? PhoneNumber, string? University, string? Major);

    public sealed record UpdateStudentProfileRequest(
        string FirstName, string LastName, string? PhoneNumber, string University, string Major);
}