namespace ServiceOrchestrator.Application.DTOs;

/// <summary>
/// DTO for tenant information returned to clients.
/// </summary>
public record TenantDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    string? ContactEmail,
    string? ContactPhone,
    string? Address,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// DTO for creating a new tenant.
/// </summary>
public record CreateTenantDto(
    string Name,
    string ConnectionString,
    string? Description = null,
    string? ContactEmail = null,
    string? ContactPhone = null,
    string? Address = null);

/// <summary>
/// DTO for updating an existing tenant.
/// </summary>
public record UpdateTenantDto(
    string Name,
    string? Description = null,
    string? ContactEmail = null,
    string? ContactPhone = null,
    string? Address = null);
