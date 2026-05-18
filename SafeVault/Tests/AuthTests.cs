using NUnit.Framework;

[TestFixture]
public class AuthTests
{
    [Test]
    public void Register_And_Login_Success()
    {
        var auth = new AuthService();
        auth.Register("ty", "ty@example.com", "Password123");

        var user = auth.Login("ty", "Password123");

        Assert.IsNotNull(user);
        Assert.AreEqual("ty", user.Username);
    }

    [Test]
    public void Login_Fails_With_Wrong_Password()
    {
        var auth = new AuthService();
        auth.Register("ty", "ty@example.com", "Password123");

        var user = auth.Login("ty", "WrongPassword");

        Assert.IsNull(user);
    }

    [Test]
    public void Admin_Access_Allowed()
    {
        var auth = new AuthService();
        var roles = new AuthorizationService();

        auth.Register("admin", "admin@example.com", "Secret123", "admin");
        var user = auth.Login("admin", "Secret123");

        Assert.IsTrue(roles.HasAccess(user!, "admin"));
    }

    [Test]
    public void User_Access_Denied_For_Admin_Features()
    {
        var auth = new AuthService();
        var roles = new AuthorizationService();

        auth.Register("ty", "ty@example.com", "Password123", "user");
        var user = auth.Login("ty", "Password123");

        Assert.IsFalse(roles.HasAccess(user!, "admin"));
    }
}
