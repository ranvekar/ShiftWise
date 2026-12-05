using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ShiftWise.Api.Data;

namespace ShiftWise.Api.Tests;

public class ShiftWiseApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(),
        $"shiftwise-test-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ShiftWiseDbContext>();
            services.RemoveAll<DbContextOptions<ShiftWiseDbContext>>();
            services.RemoveAll<
                IDbContextOptionsConfiguration<ShiftWiseDbContext>>();

            services.AddDbContext<ShiftWiseDbContext>(options =>
                options.UseSqlite(
                    $"Data Source={_databasePath};Pooling=False"));

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ShiftWiseDbContext>();

            db.Database.Migrate();
        });
    }

    protected override void Dispose(bool disposing)
    {
        try
        {
            base.Dispose(disposing);
        }
        finally
        {
            if (disposing)
            {
                foreach (var suffix in new[] { "", "-wal", "-shm" })
                {
                    var path = _databasePath + suffix;

                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }
            }
        }
    }
}