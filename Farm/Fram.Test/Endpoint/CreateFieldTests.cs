using System.Globalization;
using System.Net;
using Fram.Test.Helpers;
using Fram.Test.Infrastructure;

namespace Fram.Test.Endpoints;

public class CreateFieldTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CreateFieldTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // مساعد لبناء form لأن الـ endpoint يستخدم [FromForm]
    private static MultipartFormDataContent BuildForm(
        Guid farmId, double area, string name = "Test Field", string irrigationType = "Test Irrigation",
            string soilQuality = "Test Soil Quality",
            string location = "Test Location"
            )
    {
        return new MultipartFormDataContent
        {
            { new StringContent(farmId.ToString()), "AFarmId" },
            { new StringContent(area.ToString(CultureInfo.InvariantCulture)), "Area" },
            { new StringContent(name), "Name" },
            { new StringContent(irrigationType), "IrrigationType" },
            { new StringContent(soilQuality), "SoilQuality" },
            { new StringContent(location), "Location" }
        };
    }

    [Fact]
    public async Task CreateField_WhenAreaFits_Returns201()
    {
        // Arrange: مزرعة 100، لا حقول. نضيف حقل 50
        var farm = await TestDataSeeder.SeedFarmAsync(_factory.Services, area: 100);
        var form = BuildForm(farm.Id, area: 50);

        // Act
        var response = await _client.PostAsync("/api/v1/field/create-field", form);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateField_WhenAreaExceedsFarm_Returns400WithMessage()
    {
        // Arrange: مزرعة 100، فيها حقل 80. نضيف 30 → 110 > 100 → يجب أن يُرفض
        var farm = await TestDataSeeder.SeedFarmAsync(_factory.Services, area: 100);
        await TestDataSeeder.SeedFieldAsync(_factory.Services, farm.Id, area: 80);
        var form = BuildForm(farm.Id, area: 30);

        // Act
        var response = await _client.PostAsync("/api/v1/field/create-field", form);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("there is no enough area", body);
    }

    [Fact]
    public async Task CreateField_WhenAreaExactlyFillsFarm_Returns201()
    {
        // Arrange: مزرعة 100، فيها حقل 70. نضيف 30 → 100 بالضبط (ليس > 100)
        // هذه حالة حدّية: تكشف لو غيّر أحدهم > إلى >=
        var farm = await TestDataSeeder.SeedFarmAsync(_factory.Services, area: 100);
        await TestDataSeeder.SeedFieldAsync(_factory.Services, farm.Id, area: 70);
        var form = BuildForm(farm.Id, area: 30);

        // Act
        var response = await _client.PostAsync("/api/v1/field/create-field", form);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}