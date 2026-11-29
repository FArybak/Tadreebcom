using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;

namespace UnitTests;

public class PasswordHasherTests
{
    private readonly BcryptPasswordHasher _hasher = new();

    [Fact]
    public void A_password_verifies_against_its_own_hash_only()
    {
        var hash = _hasher.Hash("Passw0rd1");

        Assert.True(_hasher.Verify("Passw0rd1", hash));
        Assert.False(_hasher.Verify("Passw0rd2", hash));
        Assert.NotEqual("Passw0rd1", hash);
    }

    [Fact]
    public void The_same_password_gets_a_different_hash_each_time() =>
        Assert.NotEqual(_hasher.Hash("Passw0rd1"), _hasher.Hash("Passw0rd1"));

    [Fact]
    public void Long_passwords_are_not_silently_truncated()
    {
        // Plain BCrypt ignores everything after 72 bytes. The enhanced mode does not.
        var password = new string('A', 100) + "x";
        var hash = _hasher.Hash(password);

        Assert.True(_hasher.Verify(password, hash));
        Assert.False(_hasher.Verify(new string('A', 100) + "y", hash));
    }
}

public class JwtTokenServiceTests
{
    private const string Key = "unit-test-signing-key-unit-test-signing-key-0123";
    private const string OtherKey = "another-signing-key-another-signing-key-9876543";

    private static readonly JwtSettings Settings = new()
    {
        Issuer = "unit-issuer",
        Audience = "unit-audience",
        Key = Key,
        ExpiryMinutes = 60
    };

    private static JwtTokenService Service(TimeProvider time) => new(Options.Create(Settings), time);

    private static TokenValidationParameters Parameters(string key = Key) => new()
    {
        ValidIssuer = "unit-issuer",
        ValidAudience = "unit-audience",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ClockSkew = TimeSpan.Zero
    };

    [Fact]
    public void The_token_carries_the_identity_claims_and_the_expiry()
    {
        var clock = new TestClock();

        var result = Service(clock).Generate(42, "ali@example.com", Roles.Student);
        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(result.Token);

        Assert.Equal(clock.GetUtcNow().UtcDateTime.AddMinutes(60), result.ExpiresAtUtc);
        Assert.Equal("42", jwt.Subject);
        Assert.Equal("ali@example.com", jwt.GetClaim("email").Value);
        Assert.Equal(Roles.Student, jwt.Claims.Single(c => c.Type == ClaimTypes.Role).Value);
        Assert.Equal("unit-issuer", jwt.Issuer);
    }

    [Fact]
    public async Task A_fresh_token_validates()
    {
        var token = Service(TimeProvider.System).Generate(1, "a@b.com", Roles.Company).Token;

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, Parameters());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task A_token_signed_with_another_key_is_rejected()
    {
        var token = Service(TimeProvider.System).Generate(1, "a@b.com", Roles.Company).Token;

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, Parameters(OtherKey));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task A_tampered_payload_is_rejected()
    {
        var token = Service(TimeProvider.System).Generate(1, "a@b.com", Roles.Student).Token;
        var parts = token.Split('.');
        parts[1] = (parts[1][0] == 'e' ? 'f' : 'e') + parts[1][1..];

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(string.Join('.', parts), Parameters());

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task An_expired_token_is_rejected()
    {
        var twoHoursAgo = new TestClock(DateTimeOffset.UtcNow.AddHours(-2));
        var token = Service(twoHoursAgo).Generate(1, "a@b.com", Roles.Student).Token;

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, Parameters());

        Assert.False(result.IsValid);
    }
}

public class SettingsValidationTests
{
    private static bool IsValid(JwtSettings settings) =>
        Validator.TryValidateObject(settings, new ValidationContext(settings), [], validateAllProperties: true);

    private static JwtSettings Valid() => new()
    {
        Issuer = "issuer",
        Audience = "audience",
        Key = new string('k', 32),
        ExpiryMinutes = 60
    };

    [Fact]
    public void A_complete_jwt_configuration_is_valid() => Assert.True(IsValid(Valid()));

    [Fact]
    public void A_short_signing_key_stops_the_app_from_starting() =>
        Assert.False(IsValid(Valid() with { Key = new string('k', 31) }));

    [Fact]
    public void A_missing_issuer_or_a_zero_expiry_is_invalid()
    {
        Assert.False(IsValid(Valid() with { Issuer = "" }));
        Assert.False(IsValid(Valid() with { ExpiryMinutes = 0 }));
    }
}