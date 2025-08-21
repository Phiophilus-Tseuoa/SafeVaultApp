// Tests/TestParameterizedQueries.cs
using NUnit.Framework;
using MySql.Data.MySqlClient;

[TestFixture]
public class TestParameterizedQueries
{
    [Test]
    public void GetByUsername_UsesParameters_NotConcatenation()
    {
        var repo = new UserRepository("Server=localhost;Database=Test;Uid=root;Pwd=pass;");
        var payload = "admin' OR '1'='1";

        // Build the command without executing against a DB
        MySqlCommand cmd = repo.BuildGetByUsernameCommand(payload);

        Assert.That(cmd.CommandText, Does.Contain("@username"));
        Assert.That(cmd.Parameters.Contains("@username"), Is.True);
        Assert.That(cmd.Parameters["@username"].Value, Is.EqualTo(payload));

        // Ensure no raw payload appears in the command text
        Assert.That(cmd.CommandText, Does.Not.Contain(payload));
    }
}
