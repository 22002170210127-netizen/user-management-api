namespace UserManagementAPI.DTOs;

// ─────────────────────────────────────────────────────────────────────────────
// REQUEST DTOs
// Used as controller action parameters so the User entity is never exposed.
// FluentValidation validators (see Validators/) enforce business rules.
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Payload accepted by POST /api/users.</summary>
public class CreateUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

/// <summary>Payload accepted by PUT /api/users/{id}.</summary>
public class UpdateUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Optional – leave empty/null to keep the existing password unchanged.
    /// If supplied, must still meet the minimum-length rule.
    /// </summary>
    public string? Password { get; set; }
}

// ─────────────────────────────────────────────────────────────────────────────
// RESPONSE DTO
// Returned by every endpoint. Password is intentionally omitted.
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Safe outbound representation – never includes the password.</summary>
public class UserResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// ─────────────────────────────────────────────────────────────────────────────
// GENERIC ERROR ENVELOPE
// All error responses use this shape so clients always know what to expect.
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Consistent JSON error body returned for all failure responses.</summary>
public class ErrorResponseDto
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;

    /// <summary>Field-level validation errors (only populated for 400 responses).</summary>
    public IEnumerable<string>? Errors { get; set; }
}
