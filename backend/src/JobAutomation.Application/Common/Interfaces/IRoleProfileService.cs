using JobAutomation.Application.Resume.Pipeline;

namespace JobAutomation.Application.Common.Interfaces;

/// <summary>
/// Provides access to role optimization profiles.
/// Implementations cache results to avoid repeated DB hits per optimization call.
/// </summary>
public interface IRoleProfileService
{
  /// <summary>Returns all active profiles ordered by DisplayOrder.</summary>
  Task<IReadOnlyList<RoleProfileDto>> GetAllActiveAsync(CancellationToken ct = default);

  /// <summary>Returns a single profile by RoleKey, or null if not found.</summary>
  Task<RoleProfileDto?> GetByKeyAsync(string roleKey, CancellationToken ct = default);

  /// <summary>Creates a new profile or updates an existing one (matched by RoleKey).</summary>
  Task<RoleProfileDto> UpsertAsync(RoleProfileDto dto, CancellationToken ct = default);

  /// <summary>Deactivates (soft-deletes) a profile by RoleKey.</summary>
  Task DeleteAsync(string roleKey, CancellationToken ct = default);
}
