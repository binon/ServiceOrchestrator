namespace ServiceOrchestrator.API.Tests;

using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ServiceOrchestrator.Application.DTOs;

public class TenantsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TenantsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ShouldReturnOkResult()
    {
        // Act
        var response = await _client.GetAsync("/api/tenants");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetActive_ShouldReturnOkResult()
    {
        // Act
        var response = await _client.GetAsync("/api/tenants/active");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_WhenTenantDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/tenants/{nonExistentId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithValidData_ShouldReturnCreatedResult()
    {
        // Arrange
        var createDto = new CreateTenantDto(
            $"Test Tenant {Guid.NewGuid()}",
            "Server=localhost;Database=TestDb",
            "Test Description");

        // Act
        var response = await _client.PostAsJsonAsync("/api/tenants", createDto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var tenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(tenant);
        Assert.Equal(createDto.Name, tenant.Name);
    }

    [Fact]
    public async Task Create_AndThenGetById_ShouldReturnCreatedTenant()
    {
        // Arrange
        var createDto = new CreateTenantDto(
            $"Test Tenant {Guid.NewGuid()}",
            "Server=localhost;Database=TestDb");

        // Act - Create
        var createResponse = await _client.PostAsJsonAsync("/api/tenants", createDto);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdTenant = await createResponse.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(createdTenant);

        // Act - Get by ID
        var getResponse = await _client.GetAsync($"/api/tenants/{createdTenant.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var retrievedTenant = await getResponse.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(retrievedTenant);
        Assert.Equal(createdTenant.Id, retrievedTenant.Id);
        Assert.Equal(createdTenant.Name, retrievedTenant.Name);
    }

    [Fact]
    public async Task Update_WhenTenantExists_ShouldReturnOkResult()
    {
        // Arrange - Create tenant first
        var createDto = new CreateTenantDto(
            $"Test Tenant {Guid.NewGuid()}",
            "Server=localhost;Database=TestDb");

        var createResponse = await _client.PostAsJsonAsync("/api/tenants", createDto);
        var createdTenant = await createResponse.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(createdTenant);

        var updateDto = new UpdateTenantDto("Updated Tenant Name", "Updated Description");

        // Act
        var response = await _client.PutAsJsonAsync($"/api/tenants/{createdTenant.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updatedTenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(updatedTenant);
        Assert.Equal(updateDto.Name, updatedTenant.Name);
        Assert.Equal(updateDto.Description, updatedTenant.Description);
    }

    [Fact]
    public async Task Delete_WhenTenantExists_ShouldReturnNoContent()
    {
        // Arrange - Create tenant first
        var createDto = new CreateTenantDto(
            $"Test Tenant {Guid.NewGuid()}",
            "Server=localhost;Database=TestDb");

        var createResponse = await _client.PostAsJsonAsync("/api/tenants", createDto);
        var createdTenant = await createResponse.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(createdTenant);

        // Act
        var response = await _client.DeleteAsync($"/api/tenants/{createdTenant.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify tenant is deleted
        var getResponse = await _client.GetAsync($"/api/tenants/{createdTenant.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenTenantDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.DeleteAsync($"/api/tenants/{nonExistentId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Activate_WhenTenantExists_ShouldReturnOkResult()
    {
        // Arrange - Create tenant first
        var createDto = new CreateTenantDto(
            $"Test Tenant {Guid.NewGuid()}",
            "Server=localhost;Database=TestDb");

        var createResponse = await _client.PostAsJsonAsync("/api/tenants", createDto);
        var createdTenant = await createResponse.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(createdTenant);

        // Act
        var response = await _client.PostAsync($"/api/tenants/{createdTenant.Id}/activate", null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var activatedTenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(activatedTenant);
        Assert.True(activatedTenant.IsActive);
    }

    [Fact]
    public async Task Deactivate_WhenTenantExists_ShouldReturnOkResult()
    {
        // Arrange - Create tenant first
        var createDto = new CreateTenantDto(
            $"Test Tenant {Guid.NewGuid()}",
            "Server=localhost;Database=TestDb");

        var createResponse = await _client.PostAsJsonAsync("/api/tenants", createDto);
        var createdTenant = await createResponse.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(createdTenant);

        // Act
        var response = await _client.PostAsync($"/api/tenants/{createdTenant.Id}/deactivate", null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var deactivatedTenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        Assert.NotNull(deactivatedTenant);
        Assert.False(deactivatedTenant.IsActive);
    }
}
