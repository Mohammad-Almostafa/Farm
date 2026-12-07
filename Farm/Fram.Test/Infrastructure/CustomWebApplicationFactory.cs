using Farm.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Fram.Test.Infrastructure;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // اسم فريد لكل مصنع، حتى لا تتصادم قاعدة بيانات اختبار بآخر
    private readonly string _dbName = "TestDb_" + Guid.NewGuid().ToString("N");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // 1. إزالة تسجيل DbContext الحقيقي (الذي يستخدم SQL Server)
            services.RemoveAll<DbContextOptions<FarmDbContext>>();
            services.RemoveAll<FarmDbContext>();
            services.RemoveAll<IDbContextOptionsConfiguration<FarmDbContext>>();

            // 2. تسجيل InMemory بدلاً منه
            services.AddDbContext<FarmDbContext>(opt =>
                opt.UseInMemoryDatabase(_dbName));
        });
    }
}