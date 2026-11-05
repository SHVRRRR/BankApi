
using BankApi.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Tests;

public static class TestDbFactory
{
    public static async Task<(BankDbContext Context, SqliteConnection Connection)>
        CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        try
        {
            var options = new DbContextOptionsBuilder<BankDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new BankDbContext(options);

            try
            {
                await context.Database.EnsureCreatedAsync();
                return (context, connection);
            }
            catch
            {
                await context.DisposeAsync();
                throw;
            }
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
