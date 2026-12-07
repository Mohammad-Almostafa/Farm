using Farm.Domain.Entities;
using Farm.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Fram.Test.Helpers;

public static class TestDataSeeder
{
    public static async Task<AFarm> SeedFarmAsync(IServiceProvider services, double area)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FarmDbContext>();

        var farm = new AFarm
        {
            Name = "Test Farm",
            Location = "Test Location",
            WaterSource = "Test Water Source",
            Latitude = 0.0m,
            Longitude = 0.0m,
            Area = area,
        };

        db.AFarms.Add(farm);
        await db.SaveChangesAsync();
        return farm;
    }

    public static async Task<Field> SeedFieldAsync(IServiceProvider services, Guid farmId, double area)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FarmDbContext>();

        var field = new Field
        {
            AFarmId = farmId,
            IrrigationType = "Test Irrigation",
            SoilQuality = "Test Soil Quality",
            Location = "Test Location",
            Name = "Test Field",
            Area = area,
        };

        db.Fields.Add(field);
        await db.SaveChangesAsync();
        return field;
    }
}