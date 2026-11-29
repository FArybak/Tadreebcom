namespace UnitTests;

public class StringExtensionTests
{
    [Fact]
    public void Emails_are_trimmed_and_lower_cased() =>
        Assert.Equal("ali@example.com", "  Ali@Example.COM ".NormalizeEmail());

    [Theory]
    [InlineData("Backend Developer!!", "backend-developer")]
    [InlineData("  C# / .NET  Intern ", "c-net-intern")]
    [InlineData("متدرب برمجة", "متدرب-برمجة")]   // Arabic letters are kept
    [InlineData("!!!", "")]
    public void Slugs_are_url_friendly_and_unicode_aware(string title, string expected) =>
        Assert.Equal(expected, title.ToSlug());

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("  text ", "text")]
    public void Blank_text_becomes_null(string? input, string? expected) =>
        Assert.Equal(expected, input.TrimToNull());
}

public class LookupTests
{
    [Fact]
    public void Match_returns_the_canonical_spelling() =>
        Assert.Equal("Computer Science", Lookups.Match(Lookups.Majors, "  computer SCIENCE "));

    [Theory]
    [InlineData("Underwater Basket Weaving")]
    [InlineData("")]
    [InlineData(null)]
    public void Match_returns_null_for_unknown_or_blank_values(string? value) =>
        Assert.Null(Lookups.Match(Lookups.Majors, value));
}

public class PagedResultTests
{
    [Fact]
    public void Page_numbers_are_derived_from_the_total()
    {
        var first = new PagedResult<int>([1, 2, 3], 1, 12, 25);
        var last = new PagedResult<int>([1], 3, 12, 25);

        Assert.Equal(3, first.TotalPages);
        Assert.True(first.HasNext);
        Assert.False(first.HasPrevious);
        Assert.False(last.HasNext);
        Assert.True(last.HasPrevious);
    }

    [Fact]
    public void An_empty_result_has_no_pages() =>
        Assert.Equal(0, new PagedResult<int>([], 1, 12, 0).TotalPages);
}

public class JordanTimeTests
{
    [Theory]
    [InlineData("2026-06-01T20:59:59Z", "2026-06-01")]   // 23:59:59 in Jordan
    [InlineData("2026-06-01T21:00:00Z", "2026-06-02")]   // midnight in Jordan
    [InlineData("2026-06-01T09:00:00Z", "2026-06-01")]
    public void Today_is_the_calendar_day_in_Jordan(string utc, string expected)
    {
        var clock = new TestClock(DateTimeOffset.Parse(utc));

        Assert.Equal(DateOnly.Parse(expected), clock.Today());
    }

    [Fact]
    public void Utc_timestamps_are_shown_in_Jordan_time() =>
        Assert.Equal(new DateTime(2026, 6, 2, 0, 30, 0),
            new DateTime(2026, 6, 1, 21, 30, 0, DateTimeKind.Utc).ToJordanTime());

    [Fact]
    public void A_jordan_calendar_day_starts_at_the_matching_utc_instant() =>
        Assert.Equal(new DateTime(2026, 6, 1, 21, 0, 0), new DateOnly(2026, 6, 2).StartOfDayUtc());
}

public class CurrentUserExtensionTests
{
    [Fact]
    public void An_anonymous_caller_is_not_authenticated()
    {
        new TestCurrentUser().RequireUserId(Roles.Student).ShouldFailWith(CommonErrors.NotAuthenticated);
        new TestCurrentUser().RequireAdmin().ShouldFailWith(CommonErrors.NotAuthenticated);
    }

    [Fact]
    public void The_wrong_role_is_forbidden()
    {
        new TestCurrentUser().AsCompany(5).RequireUserId(Roles.Student).ShouldFailWith(CommonErrors.WrongRole);
        new TestCurrentUser().AsStudent(5).RequireAdmin().ShouldFailWith(CommonErrors.WrongRole);
    }

    [Fact]
    public void The_right_role_returns_the_user_id()
    {
        Assert.Equal(7, new TestCurrentUser().AsStudent(7).RequireUserId(Roles.Student).ShouldSucceed());
        new TestCurrentUser().AsAdmin().RequireAdmin().ShouldSucceed();
    }
}

public class ValidationExtensionTests
{
    [Fact]
    public void Validation_failures_become_validation_errors_named_after_the_property()
    {
        var errors = new LoginRequestValidator().Validate(new LoginRequest("", "")).ToErrors();

        Assert.All(errors, e => Assert.Equal(ErrorType.Validation, e.Type));
        Assert.Contains(errors, e => e.Code == "Email");
        Assert.Contains(errors, e => e.Code == "Password");
    }
}