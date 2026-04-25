using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.DTOs;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

/// <summary>
/// Handles all CRUD operations for the /api/users resource.
///
/// Design decisions:
///   • The controller is deliberately thin – all business logic lives in UserService.
///   • FluentValidation runs automatically (registered in Program.cs); the controller
///     checks ModelState only where a custom response shape is needed.
///   • Passwords are NEVER returned in any response DTO.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /api/users
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>Returns all registered users (passwords excluded).</summary>
    /// <response code="200">List of users returned successfully.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /api/users/{id}
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>Returns a single user by their ID.</summary>
    /// <param name="id">The user's primary key.</param>
    /// <response code="200">User found and returned.</response>
    /// <response code="404">No user with the given ID exists.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        if (user is null)
        {
            _logger.LogWarning("User with ID {UserId} not found.", id);
            return NotFound(new ErrorResponseDto
            {
                StatusCode = 404,
                Message = $"User with ID {id} was not found."
            });
        }

        return Ok(user);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /api/users
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>Creates a new user.</summary>
    /// <param name="dto">User data to create.</param>
    /// <response code="201">User created; Location header points to the new resource.</response>
    /// <response code="400">Validation failed – see errors array in response body.</response>
    /// <response code="409">A user with the supplied email already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserDto dto,
        [FromServices] IValidator<CreateUserDto> validator)
    {
        // Run FluentValidation manually so we can return our own error envelope
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage);
            return BadRequest(new ErrorResponseDto
            {
                StatusCode = 400,
                Message = "Validation failed.",
                Errors = errors
            });
        }

        // Email uniqueness is a business rule → service throws InvalidOperationException
        // which is caught and converted to 409 by ExceptionHandlingMiddleware
        if (await _userService.EmailExistsAsync(dto.Email))
        {
            return Conflict(new ErrorResponseDto
            {
                StatusCode = 409,
                Message = $"A user with email '{dto.Email}' already exists."
            });
        }

        var created = await _userService.CreateUserAsync(dto);

        // 201 Created with a Location header pointing to GET /api/users/{id}
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // PUT /api/users/{id}
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>Updates an existing user's data (full replacement).</summary>
    /// <param name="id">The user's primary key.</param>
    /// <param name="dto">Replacement data.</param>
    /// <response code="200">User updated successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="404">User not found.</response>
    /// <response code="409">Email already in use by another user.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateUserDto dto,
        [FromServices] IValidator<UpdateUserDto> validator)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage);
            return BadRequest(new ErrorResponseDto
            {
                StatusCode = 400,
                Message = "Validation failed.",
                Errors = errors
            });
        }

        // Check for email conflict with another user before hitting the service
        if (await _userService.EmailExistsAsync(dto.Email, excludeUserId: id))
        {
            return Conflict(new ErrorResponseDto
            {
                StatusCode = 409,
                Message = $"Email '{dto.Email}' is already in use by another account."
            });
        }

        var updated = await _userService.UpdateUserAsync(id, dto);

        if (updated is null)
        {
            return NotFound(new ErrorResponseDto
            {
                StatusCode = 404,
                Message = $"User with ID {id} was not found."
            });
        }

        return Ok(updated);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // DELETE /api/users/{id}
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>Deletes the user with the given ID.</summary>
    /// <param name="id">The user's primary key.</param>
    /// <response code="204">User deleted; no content returned.</response>
    /// <response code="404">User not found.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _userService.DeleteUserAsync(id);

        if (!deleted)
        {
            return NotFound(new ErrorResponseDto
            {
                StatusCode = 404,
                Message = $"User with ID {id} was not found."
            });
        }

        return NoContent();
    }
}


// =============================================================================
// ██████╗ ███████╗██████╗ ██╗   ██╗ ██████╗  ██████╗ ██╗███╗  ██╗ ██████╗
// ██╔══██╗██╔════╝██╔══██╗██║   ██║██╔════╝ ██╔════╝ ██║████╗ ██║██╔════╝
// ██║  ██║█████╗  ██████╔╝██║   ██║██║  ███╗██║  ███╗██║██╔██╗██║██║  ███╗
// ██║  ██║██╔══╝  ██╔══██╗██║   ██║██║   ██║██║   ██║██║██║╚████║██║   ██║
// ██████╔╝███████╗██████╔╝╚██████╔╝╚██████╔╝╚██████╔╝██║██║ ╚███║╚██████╔╝
// ╚═════╝ ╚══════╝╚═════╝  ╚═════╝  ╚═════╝  ╚═════╝ ╚═╝╚═╝  ╚══╝ ╚═════╝
//
// GITHUB COPILOT DEBUGGING SECTION
// Required by Assignment Requirement #7
// =============================================================================

/*
 * ┌─────────────────────────────────────────────────────────────────────────┐
 * │  SCENARIO 1 – NULL REFERENCE EXCEPTION (async context)                  │
 * └─────────────────────────────────────────────────────────────────────────┘
 *
 * CONTEXT
 * -------
 * A junior developer calls GetByIdAsync() inside UpdateUserAsync() but forgets
 * to await it.  In C# 8+, calling an async method without 'await' returns a
 * Task<T>, not the T itself.  The variable holds a hot Task object – which is
 * always non-null – so the null check below it is never triggered, and
 * 'existing.Name' throws a NullReferenceException at runtime.
 *
 * BEFORE  (buggy code)
 * --------------------
 *
 *   public async Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto dto)
 *   {
 *       // ❌ BUG: missing 'await' – 'existing' is Task<User?>, not User?
 *       var existing = _repository.GetByIdAsync(id);
 *
 *       if (existing is null)          // Task object is never null → branch skipped
 *           return null;
 *
 *       existing.Name = dto.Name;      // 💥 NullReferenceException here
 *       ...
 *   }
 *
 * HOW GITHUB COPILOT HELPS
 * -------------------------
 * When you open this file with Copilot enabled:
 *
 *   1. Copilot Chat → "Explain this method" flags the missing 'await' and
 *      explains why the null guard is unreachable.
 *
 *   2. Inline suggestion: as soon as you type
 *         var existing = _repository.
 *      Copilot autocompletes to:
 *         var existing = await _repository.GetByIdAsync(id);
 *      because it recognises the async repository pattern used throughout
 *      the file.
 *
 *   3. /fix in Copilot Chat produces the corrected version below and explains
 *      the async/await contract.
 *
 * AFTER  (fixed code – also the real implementation above)
 * ---------------------------------------------------------
 *
 *   public async Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto dto)
 *   {
 *       // ✅ FIX: 'await' unwraps the Task<User?> to User?
 *       var existing = await _repository.GetByIdAsync(id);
 *
 *       if (existing is null)    // now correctly evaluates the entity
 *           return null;
 *
 *       existing.Name = dto.Name.Trim();   // safe – null guard above has run
 *       ...
 *   }
 *
 * ─────────────────────────────────────────────────────────────────────────────
 *
 * ┌─────────────────────────────────────────────────────────────────────────┐
 * │  SCENARIO 2 – ENTITY EXPOSED INSTEAD OF DTO (data-leak bug)             │
 * └─────────────────────────────────────────────────────────────────────────┘
 *
 * CONTEXT
 * -------
 * A developer shortcuts the mapping step and returns the raw User entity from
 * the controller.  Because User.Password is a public property, ASP.NET Core's
 * JSON serialiser includes it in the HTTP response, leaking password data.
 *
 * BEFORE  (buggy code)
 * --------------------
 *
 *   [HttpGet("{id:int}")]
 *   public async Task<IActionResult> GetById(int id)
 *   {
 *       // ❌ BUG: returning entity directly exposes Password in JSON output
 *       var user = await _repository.GetByIdAsync(id);
 *       if (user is null) return NotFound();
 *       return Ok(user);   // { "id":1, "name":"Alice", "password":"alice123" }
 *   }
 *
 * HOW GITHUB COPILOT HELPS
 * -------------------------
 *   1. Copilot Chat → "Review this controller for security issues" immediately
 *      flags that a domain entity is being serialised and suggests mapping to
 *      a response DTO.
 *
 *   2. Copilot generates the DTO mapping boilerplate automatically when you
 *      type:  return Ok(new UserResponse
 *
 * AFTER  (fixed code)
 * -------------------
 *
 *   [HttpGet("{id:int}")]
 *   public async Task<IActionResult> GetById(int id)
 *   {
 *       // ✅ FIX: service returns UserResponseDto which has no Password field
 *       var user = await _userService.GetUserByIdAsync(id);
 *       if (user is null)
 *           return NotFound(new ErrorResponseDto { StatusCode=404, Message="Not found." });
 *       return Ok(user);   // { "id":1, "name":"Alice", "email":"alice@example.com" }
 *   }
 */
