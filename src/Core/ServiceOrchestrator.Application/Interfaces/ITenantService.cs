namespace ServiceOrchestrator.Application.Interfaces;

using ServiceOrchestrator.Application.DTOs;

/// <summary>
/// Service interface for tenant management operations.
/// </summary>
public interface ITenantService
{
    Task<TenantDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TenantDto?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TenantDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TenantDto>> GetActiveTenantsAsync(CancellationToken cancellationToken = default);
    Task<TenantDto> CreateAsync(CreateTenantDto dto, CancellationToken cancellationToken = default);
    Task<TenantDto> UpdateAsync(Guid id, UpdateTenantDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TenantDto> ActivateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TenantDto> DeactivateAsync(Guid id, CancellationToken cancellationToken = default);
}
