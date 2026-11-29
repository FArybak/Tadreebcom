namespace Application.Interfaces
{
    public interface ICurrentUser
    {
        int? UserId { get; }
        string? Role { get; }
        bool IsAuthenticated { get; }
    }
}