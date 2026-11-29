namespace TestSupport;

public sealed class TestCurrentUser : ICurrentUser
{
    public int? UserId { get; private set; }
    public string? Role { get; private set; }
    public bool IsAuthenticated => UserId is not null;

    public TestCurrentUser AsAnonymous() => Set(null, null);
    public TestCurrentUser AsStudent(int id) => Set(id, Roles.Student);
    public TestCurrentUser AsCompany(int id) => Set(id, Roles.Company);
    public TestCurrentUser AsAdmin() => Set(0, Roles.Admin);   // the admin has no database row

    private TestCurrentUser Set(int? id, string? role)
    {
        UserId = id;
        Role = role;
        return this;
    }
}