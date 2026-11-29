using ErrorOr;

namespace Application.Features.Account
{
    public static class AccountErrors
    {
        public static Error PasswordIncorrect =>
            Error.Validation("Account.PasswordIncorrect", "The password you entered is incorrect.");

        public static Error AdminManagedByConfiguration =>
            Error.Forbidden("Account.AdminManagedByConfiguration",
                "The admin account is managed through server configuration.");

        public static Error CompanyHasApplications =>
            Error.Conflict("Account.CompanyHasApplications",
                "A company that has received applications cannot delete its account. Close your internships and contact an administrator.");
    }
}