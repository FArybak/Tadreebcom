using Application.Common.Constants;
using Application.Interfaces;
using ErrorOr;

namespace Application.Common
{
    public static class CurrentUserExtensions
    {
        // Returns the logged-in user's id only if they are authenticated AND have the expected role.
        public static ErrorOr<int> RequireUserId(this ICurrentUser user, string role)
        {
            if (!user.IsAuthenticated || user.UserId is null)
                return CommonErrors.NotAuthenticated;

            if (user.Role != role)
                return CommonErrors.WrongRole;

            return user.UserId.Value;
        }

        // The admin has no database row, so only the role matters.
        public static ErrorOr<Success> RequireAdmin(this ICurrentUser user)
        {
            if (!user.IsAuthenticated)
                return CommonErrors.NotAuthenticated;

            if (user.Role != Roles.Admin)
                return CommonErrors.WrongRole;

            return Result.Success;
        }
    }
}