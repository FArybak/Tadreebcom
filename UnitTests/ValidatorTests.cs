namespace UnitTests;

public class AuthValidatorTests
{
    private readonly RegisterStudentRequestValidator _student = new();
    private readonly RegisterCompanyRequestValidator _company = new();
    private readonly LoginRequestValidator _login = new();

    private static RegisterStudentRequest ValidStudent() => new(
        "fadi.k", "Fadi", "Khlifat", "fadi@example.com", "+962791234567",
        "Passw0rdX", "Al-Balqa Applied University", "Computer Science");

    private static RegisterCompanyRequest ValidCompany() => new(
        "Tadreeb Co", "hr@tadreeb.com", "0791234567", "Passw0rdX", "Amman", "IT Services", "https://tadreeb.com");

    [Fact]
    public void A_valid_student_passes() =>
        _student.TestValidate(ValidStudent()).ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData("short1A")]         // too short
    [InlineData("alllowercase1")]   // no uppercase
    [InlineData("ALLUPPERCASE1")]   // no lowercase
    [InlineData("NoDigitsHere")]    // no digit
    public void Weak_passwords_are_rejected(string password) =>
        _student.TestValidate(ValidStudent() with { Password = password })
            .ShouldHaveValidationErrorFor(x => x.Password);

    [Theory]
    [InlineData("plainaddress")]
    [InlineData("@no-user.com")]
    [InlineData("user@")]
    [InlineData("")]
    public void Invalid_emails_are_rejected(string email) =>
        _student.TestValidate(ValidStudent() with { Email = email })
            .ShouldHaveValidationErrorFor(x => x.Email);

    [Fact]
    public void An_email_longer_than_the_column_is_rejected() =>
        _student.TestValidate(ValidStudent() with { Email = new string('a', 190) + "@x.com" })
            .ShouldHaveValidationErrorFor(x => x.Email);

    [Theory]
    [InlineData("ab")]
    [InlineData("has space")]
    [InlineData("bad!char")]
    public void Invalid_usernames_are_rejected(string username) =>
        _student.TestValidate(ValidStudent() with { Username = username })
            .ShouldHaveValidationErrorFor(x => x.Username);

    [Fact]
    public void Major_matches_the_fixed_list_ignoring_case() =>
        _student.TestValidate(ValidStudent() with { Major = "computer science" })
            .ShouldNotHaveValidationErrorFor(x => x.Major);

    [Fact]
    public void An_unknown_major_is_rejected() =>
        _student.TestValidate(ValidStudent() with { Major = "Underwater Basket Weaving" })
            .ShouldHaveValidationErrorFor(x => x.Major);

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("0791234567", true)]
    [InlineData("+962791234567", true)]
    [InlineData("123", false)]
    [InlineData("079-123-4567", false)]
    [InlineData("call me", false)]
    public void Phone_is_optional_but_must_be_valid_when_given(string? phone, bool valid)
    {
        var result = _student.TestValidate(ValidStudent() with { PhoneNumber = phone });

        if (valid) result.ShouldNotHaveValidationErrorFor(x => x.PhoneNumber);
        else result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
    }

    [Fact]
    public void A_valid_company_passes() =>
        _company.TestValidate(ValidCompany()).ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData("ftp://example.com")]
    [InlineData("not a url")]
    [InlineData("javascript:alert(1)")]
    public void Only_http_and_https_websites_are_accepted(string website) =>
        _company.TestValidate(ValidCompany() with { Website = website })
            .ShouldHaveValidationErrorFor(x => x.Website);

    [Fact]
    public void The_website_is_optional() =>
        _company.TestValidate(ValidCompany() with { Website = null })
            .ShouldNotHaveValidationErrorFor(x => x.Website);

    [Fact]
    public void City_and_industry_must_come_from_the_fixed_lists()
    {
        var result = _company.TestValidate(ValidCompany() with { City = "Atlantis", Industry = "Piracy" });

        result.ShouldHaveValidationErrorFor(x => x.City);
        result.ShouldHaveValidationErrorFor(x => x.Industry);
    }

    [Fact]
    public void Login_is_deliberately_lenient_about_the_password_rules() =>
        _login.TestValidate(new LoginRequest("a@b.com", "x")).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Login_requires_both_fields()
    {
        var result = _login.TestValidate(new LoginRequest("", ""));

        result.ShouldHaveValidationErrorFor(x => x.Email);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }
}

public class InternshipValidatorTests
{
    private readonly SaveInternshipRequestValidator _save = new();
    private readonly InternshipSearchRequestValidator _search = new();
    private readonly PageRequestValidator _page = new();

    private static SaveInternshipRequest Valid() => new(
        "Backend Intern", "Build APIs", "Amman", "Remote", "Web", "Computer Science", 3);

    [Fact]
    public void A_valid_internship_passes() =>
        _save.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(1000, true)]
    [InlineData(1001, false)]
    public void Capacity_must_be_between_1_and_1000(int max, bool valid)
    {
        var result = _save.TestValidate(Valid() with { MaxApplicants = max });

        if (valid) result.ShouldNotHaveValidationErrorFor(x => x.MaxApplicants);
        else result.ShouldHaveValidationErrorFor(x => x.MaxApplicants);
    }

    [Fact]
    public void Lookup_values_are_case_insensitive() =>
        _save.TestValidate(Valid() with { Location = "irbid", WorkType = "hybrid", TargetMajor = "cybersecurity" })
            .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Unknown_lookup_values_are_rejected()
    {
        var result = _save.TestValidate(Valid() with { Location = "Gotham", WorkType = "Teleport", TargetMajor = "Alchemy" });

        result.ShouldHaveValidationErrorFor(x => x.Location);
        result.ShouldHaveValidationErrorFor(x => x.WorkType);
        result.ShouldHaveValidationErrorFor(x => x.TargetMajor);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_title_is_required(string title) =>
        _save.TestValidate(Valid() with { Title = title }).ShouldHaveValidationErrorFor(x => x.Title);

    [Fact]
    public void A_title_over_255_characters_is_rejected() =>
        _save.TestValidate(Valid() with { Title = new string('t', 256) }).ShouldHaveValidationErrorFor(x => x.Title);

    [Fact]
    public void Search_filters_are_lenient_so_an_unknown_value_just_matches_nothing() =>
        _search.TestValidate(new InternshipSearchRequest("anything", "No Such Major", "Nowhere", "Maybe"))
            .ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData(0, 12, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 51, false)]
    [InlineData(10_001, 12, false)]
    [InlineData(1, 50, true)]
    [InlineData(10_000, 1, true)]
    public void Paging_is_bounded(int page, int pageSize, bool valid) =>
        Assert.Equal(valid, _page.TestValidate(new PageRequest(page, pageSize)).IsValid);
}

public class StatusAndAdminValidatorTests
{
    [Theory]
    [InlineData(ApplicationStatus.Pending, false)]
    [InlineData(ApplicationStatus.Approved, true)]
    [InlineData(ApplicationStatus.Rejected, true)]
    public void A_company_can_only_approve_or_reject_an_application(ApplicationStatus status, bool valid) =>
        Assert.Equal(valid, new SetApplicationStatusRequestValidator().Validate(new SetApplicationStatusRequest(status)).IsValid);

    [Theory]
    [InlineData(ProviderStatus.Pending, false)]
    [InlineData(ProviderStatus.Approved, true)]
    [InlineData(ProviderStatus.Rejected, true)]
    public void An_admin_can_only_approve_or_reject_a_company(ProviderStatus status, bool valid) =>
        Assert.Equal(valid, new SetCompanyStatusRequestValidator().Validate(new SetCompanyStatusRequest(status)).IsValid);

    [Theory]
    [InlineData(InternshipStatus.Pending, false)]
    [InlineData(InternshipStatus.Full, false)]
    [InlineData(InternshipStatus.Closed, false)]
    [InlineData(InternshipStatus.Approved, true)]
    [InlineData(InternshipStatus.Rejected, true)]
    public void An_admin_can_only_approve_or_reject_an_internship(InternshipStatus status, bool valid) =>
        Assert.Equal(valid, new SetInternshipStatusRequestValidator().Validate(new SetInternshipStatusRequest(status)).IsValid);

    [Fact]
    public void The_application_report_rejects_a_reversed_date_range()
    {
        var validator = new AdminApplicationsRequestValidator();

        var reversed = new AdminApplicationsRequest(From: new DateOnly(2026, 6, 10), To: new DateOnly(2026, 6, 1));
        var ordered = new AdminApplicationsRequest(From: new DateOnly(2026, 6, 1), To: new DateOnly(2026, 6, 1));

        validator.TestValidate(reversed).ShouldHaveValidationErrorFor(x => x.To);
        validator.TestValidate(ordered).ShouldNotHaveAnyValidationErrors();   // both ends are inclusive
    }

    [Fact]
    public void The_application_report_rejects_absurd_dates() =>
        new AdminApplicationsRequestValidator()
            .TestValidate(new AdminApplicationsRequest(From: new DateOnly(1900, 1, 1)))
            .ShouldHaveValidationErrorFor(x => x.From);

    [Fact]
    public void The_new_password_must_differ_from_the_current_one()
    {
        var validator = new ChangePasswordRequestValidator();

        validator.TestValidate(new ChangePasswordRequest("SamePassw0rd", "SamePassw0rd"))
            .ShouldHaveValidationErrorFor(x => x.NewPassword);
        validator.TestValidate(new ChangePasswordRequest("OldPassw0rd", "NewPassw0rd"))
            .ShouldNotHaveAnyValidationErrors();
    }
}