namespace ServiceOrchestrator.Domain.Entities;

using ServiceOrchestrator.Domain.Common;

/// <summary>
/// Represents a tenant in the multi-tenant system.
/// </summary>
public class Tenant : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string ConnectionString { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public string? ContactEmail { get; private set; }
    public string? ContactPhone { get; private set; }
    public string? Address { get; private set; }

    private Tenant() { } // For EF Core

    public static Tenant Create(
        string name,
        string connectionString,
        string? description = null,
        string? contactEmail = null,
        string? contactPhone = null,
        string? address = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("ConnectionString cannot be empty.", nameof(connectionString));

        return new Tenant
        {
            Name = name,
            ConnectionString = connectionString,
            Description = description,
            ContactEmail = contactEmail,
            ContactPhone = contactPhone,
            Address = address
        };
    }

    public void Update(
        string name,
        string? description = null,
        string? contactEmail = null,
        string? contactPhone = null,
        string? address = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));

        Name = name;
        Description = description;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Address = address;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateConnectionString(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("ConnectionString cannot be empty.", nameof(connectionString));

        ConnectionString = connectionString;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
