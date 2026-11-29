using ErrorOr;

namespace Application.Features.Auth
{
    public static class AuthErrors // We here are using the generic ValidationExtensions class what we have created to define a set of error codes, with the (PropertyName, ErrorMessage).
    {
        public static Error InvalidCredentials =>
            Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password.");

        public static Error EmailTaken =>
            Error.Conflict("Auth.EmailTaken", "An account with this email already exists.");

        public static Error UsernameTaken =>
            Error.Conflict("Auth.UsernameTaken", "This username is already taken.");

        public static Error CompanyPending =>
            Error.Forbidden("Auth.CompanyPending", "Your company account is waiting for admin approval.");

        public static Error CompanyRejected =>
            Error.Forbidden("Auth.CompanyRejected", "Your company registration was rejected.");
    }
}