namespace ServiceOrchestrator.Application.Tests;

using Moq;
using ServiceOrchestrator.Application.DTOs;
using ServiceOrchestrator.Application.Services;
using ServiceOrchestrator.Domain.Entities;
using ServiceOrchestrator.Domain.Interfaces;
using ServiceOrchestrator.Shared.Exceptions;

public class TenantServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<ITenantRepository> _mockTenantRepository;
    private readonly TenantService _tenantService;

    public TenantServiceTests()
    {
        _mockTenantRepository = new Mock<ITenantRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockUnitOfWork.Setup(u => u.Tenants).Returns(_mockTenantRepository.Object);
        _tenantService = new TenantService(_mockUnitOfWork.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTenantExists_ShouldReturnTenantDto()
    {
        // Arrange
        var tenant = Tenant.Create("Test Tenant", "Server=localhost;Database=TestDb");
        _mockTenantRepository.Setup(r => r.GetByIdAsync(tenant.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        var result = await _tenantService.GetByIdAsync(tenant.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(tenant.Id, result.Id);
        Assert.Equal(tenant.Name, result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTenantDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockTenantRepository.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act
        var result = await _tenantService.GetByIdAsync(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WithValidDto_ShouldCreateAndReturnTenantDto()
    {
        // Arrange
        var createDto = new CreateTenantDto("New Tenant", "Server=localhost;Database=NewDb", "Description");
        _mockTenantRepository.Setup(r => r.NameExistsAsync(createDto.Name, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mockTenantRepository.Setup(r => r.AddAsync(It.IsAny<Tenant>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant t, CancellationToken _) => t);
        _mockUnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _tenantService.CreateAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createDto.Name, result.Name);
        Assert.Equal(createDto.Description, result.Description);
        _mockTenantRepository.Verify(r => r.AddAsync(It.IsAny<Tenant>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenNameExists_ShouldThrowConflictException()
    {
        // Arrange
        var createDto = new CreateTenantDto("Existing Tenant", "Server=localhost;Database=ExistingDb");
        _mockTenantRepository.Setup(r => r.NameExistsAsync(createDto.Name, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(() => _tenantService.CreateAsync(createDto));
    }

    [Fact]
    public async Task UpdateAsync_WhenTenantExists_ShouldUpdateAndReturnTenantDto()
    {
        // Arrange
        var tenant = Tenant.Create("Original Tenant", "Server=localhost;Database=OriginalDb");
        var updateDto = new UpdateTenantDto("Updated Tenant", "Updated Description");

        _mockTenantRepository.Setup(r => r.GetByIdAsync(tenant.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _mockTenantRepository.Setup(r => r.NameExistsAsync(updateDto.Name, tenant.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mockUnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _tenantService.UpdateAsync(tenant.Id, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updateDto.Name, result.Name);
        Assert.Equal(updateDto.Description, result.Description);
    }

    [Fact]
    public async Task UpdateAsync_WhenTenantDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var updateDto = new UpdateTenantDto("Updated Tenant");
        _mockTenantRepository.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _tenantService.UpdateAsync(id, updateDto));
    }

    [Fact]
    public async Task DeleteAsync_WhenTenantExists_ShouldDeleteTenant()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockTenantRepository.Setup(r => r.ExistsAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockUnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _tenantService.DeleteAsync(id);

        // Assert
        _mockTenantRepository.Verify(r => r.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenTenantDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockTenantRepository.Setup(r => r.ExistsAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _tenantService.DeleteAsync(id));
    }

    [Fact]
    public async Task ActivateAsync_WhenTenantExists_ShouldActivateAndReturnTenantDto()
    {
        // Arrange
        var tenant = Tenant.Create("Test Tenant", "Server=localhost;Database=TestDb");
        tenant.Deactivate();

        _mockTenantRepository.Setup(r => r.GetByIdAsync(tenant.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _mockUnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _tenantService.ActivateAsync(tenant.Id);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task DeactivateAsync_WhenTenantExists_ShouldDeactivateAndReturnTenantDto()
    {
        // Arrange
        var tenant = Tenant.Create("Test Tenant", "Server=localhost;Database=TestDb");

        _mockTenantRepository.Setup(r => r.GetByIdAsync(tenant.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _mockUnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _tenantService.DeactivateAsync(tenant.Id);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsActive);
    }
}
