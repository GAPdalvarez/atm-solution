using ATM.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace ATM.Web.Infrastructure;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Accounts.AnyAsync())
            return;

        db.Accounts.AddRange(
            new Account { Number = "1001", DisplayName = "Primary", Balance = 500.00m },
            new Account { Number = "1002", DisplayName = "Savings", Balance = 5000.00m });

        await db.SaveChangesAsync();
    }
}
