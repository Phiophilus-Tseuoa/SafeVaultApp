// Tests/TestAccessControl.cs
using NUnit.Framework;
using Microsoft.AspNetCore.Identity;

[TestFixture]
public class TestAccessControl
{
    private IAuthService _auth = null!;

    [SetUp]
    public void Setup()
    {
        var hasher = new PasswordHasher<AppUser>();
        _auth = new AuthService(hasher);
    }

    [Test]
    public void InvalidLogin_ShouldReturnNull()
    {
        var result = _auth.Authenticate("unknown", "wrongpass");
        Assert.That(result, Is.Null, "Authentication should fail for unknown user");
    }

    [Test]
    public void WrongPassword_ShouldFail()
    {
        var result = _auth.Authenticate("admin", "WrongPass");
        Assert.That(result, Is.Null, "Authentication should fail for incorrect password");
    }

    [Test]
    public void AdminUser_ShouldHaveAdminRole()
    {
        var result = _auth.Authenticate("admin", "AdminPass123!");
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Role, Is.EqualTo("admin"));
    }

    [Test]
    public void RegularUser_ShouldNotAccessAdminArea()
    {
        var user = _auth.Authenticate("alice", "UserPass456!");
        Assert.That(user!.Role, Is.EqualTo("user"));

        // Simulate access check
        bool canAccessAdmin = user.Role == "admin";
        Assert.That(canAccessAdmin, Is.False, "Non-admin user should be denied");
    }

    [Test]
    public void AdminUser_ShouldAccessAdminArea()
    {
        var user = _auth.Authenticate("admin", "AdminPass123!");
        bool canAccessAdmin = user!.Role == "admin";
        Assert.That(canAccessAdmin, Is.True, "Admin user should be allowed");
    }
}
