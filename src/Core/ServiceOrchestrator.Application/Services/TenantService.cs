namespace ServiceOrchestrator.Application.Services;

using ServiceOrchestrator.Application.DTOs;
using ServiceOrchestrator.Application.Interfaces;
using ServiceOrchestrator.Domain.Entities;
using ServiceOrchestrator.Domain.Interfaces;
using ServiceOrchestrator.Shared.Exceptions;

/// <summary>
/// Service implementation for tenant management operations.
/// </summary>
public class TenantService : ITenantService
{
    private readonly IUnitOfWork _unitOfWork;

    public TenantService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TenantDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(id, cancellationToken);
        return tenant is null ? null : MapToDto(tenant);
    }

    public async Task<TenantDto?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var tenant = await _unitOfWork.Tenants.GetByNameAsync(name, cancellationToken);
        return tenant is null ? null : MapToDto(tenant);
    }

    public async Task<IReadOnlyList<TenantDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tenants = await _unitOfWork.Tenants.GetAllAsync(cancellationToken);
        return tenants.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<TenantDto>> GetActiveTenantsAsync(CancellationToken cancellationToken = default)
    {
        var tenants = await _unitOfWork.Tenants.GetActiveTenantsAsync(cancellationToken);
        return tenants.Select(MapToDto).ToList();
    }

    public async Task<TenantDto> CreateAsync(CreateTenantDto dto, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Tenants.NameExistsAsync(dto.Name, null, cancellationToken))
        {
            throw new ConflictException("Tenant", dto.Name);
        }

        var tenant = Tenant.Create(
            dto.Name,
            dto.ConnectionString,
            dto.Description,
            dto.ContactEmail,
            dto.ContactPhone,
            dto.Address);

        await _unitOfWork.Tenants.AddAsync(tenant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(tenant);
    }

    public async Task<TenantDto> UpdateAsync(Guid id, UpdateTenantDto dto, CancellationToken cancellationToken = default)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Tenant", id);

        if (await _unitOfWork.Tenants.NameExistsAsync(dto.Name, id, cancellationToken))
        {
            throw new ConflictException("Tenant", dto.Name);
        }

        tenant.Update(
            dto.Name,
            dto.Description,
            dto.ContactEmail,
            dto.ContactPhone,
            dto.Address);

        await _unitOfWork.Tenants.UpdateAsync(tenant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(tenant);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!await _unitOfWork.Tenants.ExistsAsync(id, cancellationToken))
        {
            throw new NotFoundException("Tenant", id);
        }

        await _unitOfWork.Tenants.DeleteAsync(id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<TenantDto> ActivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Tenant", id);

        tenant.Activate();
        await _unitOfWork.Tenants.UpdateAsync(tenant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(tenant);
    }

    public async Task<TenantDto> DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Tenant", id);

        tenant.Deactivate();
        await _unitOfWork.Tenants.UpdateAsync(tenant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(tenant);
    }

    private static TenantDto MapToDto(Tenant tenant)
    {
        return new TenantDto(
            tenant.Id,
            tenant.Name,
            tenant.Description,
            tenant.IsActive,
            tenant.ContactEmail,
            tenant.ContactPhone,
            tenant.Address,
            tenant.CreatedAt,
            tenant.UpdatedAt);
    }
}
