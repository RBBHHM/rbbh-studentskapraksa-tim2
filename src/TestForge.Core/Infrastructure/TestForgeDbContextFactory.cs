using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TestForge.Core.Infrastructure;

/// <summary>
/// Design-time factory — potrebna za `dotnet ef migrations` kada je DbContext u library-ju,
/// ne u web projektu.
/// </summary>
public class TestForgeDbContextFactory : IDesignTimeDbContextFactory<TestForgeDbContext>
{
    public TestForgeDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<TestForgeDbContext>()
            .UseNpgsql("Host=localhost;Database=studentskapraksa;Username=student;Password=changeme")
            .Options;
        return new TestForgeDbContext(opts);
    }
}
