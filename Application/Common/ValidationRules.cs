using Application.Common.Constants;
using Application.Common.Constants.Application.Common.Constants;
using FluentValidation;

namespace Application.Common
{
    public static class ValidationRules
    {
        public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule) =>
            rule.NotEmpty().MaximumLength(191).EmailAddress();

        public static IRuleBuilderOptions<T, string> ValidPassword<T>(this IRuleBuilder<T, string> rule) =>
            rule.NotEmpty()
                .MinimumLength(8)
                .MaximumLength(128)
                .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter.")
                .Matches("[a-z]").WithMessage("Password must contain a lowercase letter.")
                .Matches("[0-9]").WithMessage("Password must contain a digit.");

        public static IRuleBuilderOptions<T, string?> ValidPhone<T>(this IRuleBuilder<T, string?> rule) =>
            rule.Matches(@"^\+?[0-9]{7,15}$").WithMessage("Phone number is not valid.");

        public static IRuleBuilderOptions<T, string?> ValidHttpUrl<T>(this IRuleBuilder<T, string?> rule) =>
            rule.MaximumLength(255)
                .Must(value => Uri.TryCreate(value, UriKind.Absolute, out var uri)
                       && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                .WithMessage("Website must be a valid http or https URL.");

        public static IRuleBuilderOptions<T, string> OneOf<T>(this IRuleBuilder<T, string> rule, IReadOnlyList<string> allowed, string fieldName) =>
            rule.Must(value => Lookups.Match(allowed, value) is not null)
                .WithMessage($"{fieldName} must be one of: {string.Join(", ", allowed)}.");

        public static IRuleBuilderOptions<T, int> ValidPage<T>(this IRuleBuilder<T, int> rule) =>
            rule.InclusiveBetween(1, PagingDefaults.MaxPage);

        public static IRuleBuilderOptions<T, int> ValidPageSize<T>(this IRuleBuilder<T, int> rule) =>
            rule.InclusiveBetween(1, PagingDefaults.MaxPageSize);
    }
}