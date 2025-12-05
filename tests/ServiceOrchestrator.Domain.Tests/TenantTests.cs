namespace ServiceOrchestrator.Domain.Tests;

using ServiceOrchestrator.Domain.Entities;

public class TenantTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateTenant()
    {
        // Arrange
        var name = "Test Tenant";
        var connectionString = "Server=localhost;Database=TestDb";

        // Act
        var tenant = Tenant.Create(name, connectionString);

        // Assert
        Assert.NotEqual(Guid.Empty, tenant.Id);
        Assert.Equal(name, tenant.Name);
        Assert.Equal(connectionString, tenant.ConnectionString);
        Assert.True(tenant.IsActive);
        Assert.NotEqual(default, tenant.CreatedAt);
    }

    [Fact]
    public void Create_WithOptionalData_ShouldCreateTenantWithAllProperties()
    {
        // Arrange
        var name = "Test Tenant";
        var connectionString = "Server=localhost;Database=TestDb";
        var description = "Test Description";
        var email = "test@example.com";
        var phone = "123-456-7890";
        var address = "123 Test St";

        // Act
        var tenant = Tenant.Create(name, connectionString, description, email, phone, address);

        // Assert
        Assert.Equal(name, tenant.Name);
        Assert.Equal(description, tenant.Description);
        Assert.Equal(email, tenant.ContactEmail);
        Assert.Equal(phone, tenant.ContactPhone);
        Assert.Equal(address, tenant.Address);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrowArgumentException(string? invalidName)
    {
        // Arrange
        var connectionString = "Server=localhost;Database=TestDb";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Tenant.Create(invalidName!, connectionString));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidConnectionString_ShouldThrowArgumentException(string? invalidConnectionString)
    {
        // Arrange
        var name = "Test Tenant";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Tenant.Create(name, invalidConnectionString!));
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateTenant()
    {
        // Arrange
        var tenant = Tenant.Create("Original Name", "Server=localhost;Database=TestDb");
        var newName = "Updated Name";
        var newDescription = "Updated Description";

        // Act
        tenant.Update(newName, newDescription);

        // Assert
        Assert.Equal(newName, tenant.Name);
        Assert.Equal(newDescription, tenant.Description);
        Assert.NotNull(tenant.UpdatedAt);
    }

    [Fact]
    public void UpdateConnectionString_WithValidData_ShouldUpdateConnectionString()
    {
        // Arrange
        var tenant = Tenant.Create("Test Tenant", "Server=localhost;Database=OldDb");
        var newConnectionString = "Server=localhost;Database=NewDb";

        // Act
        tenant.UpdateConnectionString(newConnectionString);

        // Assert
        Assert.Equal(newConnectionString, tenant.ConnectionString);
        Assert.NotNull(tenant.UpdatedAt);
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var tenant = Tenant.Create("Test Tenant", "Server=localhost;Database=TestDb");
        tenant.Deactivate();

        // Act
        tenant.Activate();

        // Assert
        Assert.True(tenant.IsActive);
        Assert.NotNull(tenant.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var tenant = Tenant.Create("Test Tenant", "Server=localhost;Database=TestDb");

        // Act
        tenant.Deactivate();

        // Assert
        Assert.False(tenant.IsActive);
        Assert.NotNull(tenant.UpdatedAt);
    }
}
