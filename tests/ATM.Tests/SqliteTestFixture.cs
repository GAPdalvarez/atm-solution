using ATM.Web.Domain;
using ATM.Web.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ATM.Tests;

public class SqliteTestFixture : IDisposable
{
    private readonly SqliteConnection _connection;

    public SqliteTestFixture()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        using var db = CreateContext();
        db.Database.EnsureCreated();
    }

    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        return new AppDbContext(options);
    }

    public async Task<Account> SeedAccountAsync(string number, string displayName, decimal balance)
    {
        using var db = CreateContext();
        var account = new Account { Number = number, DisplayName = displayName, Balance = balance };
        db.Accounts.Add(account);
        await db.SaveChangesAsync();
        return account;
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
