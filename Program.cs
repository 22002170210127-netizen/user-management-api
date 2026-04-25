using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.DTOs;
using UserManagementAPI.Middleware;
using UserManagementAPI.Repositories;
using UserManagementAPI.Services;
using UserManagementAPI.Validators;

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────────────────────────────────────
// 1. CONTROLLERS
// ──────────────────────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Suppress the default 400 response so our ValidationMiddleware / action
        // filter handles it instead, giving us a consistent error envelope.
        options.SuppressModelStateInvalidFilter = true;
    });

// ──────────────────────────────────────────────────────────────────────────────
// 2. FLUENT VALIDATION
// ──────────────────────────────────────────────────────────────────────────────
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserDtoValidator>();

// ──────────────────────────────────────────────────────────────────────────────
// 3. ENTITY FRAMEWORK CORE – IN-MEMORY DATABASE
// ──────────────────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("UserManagementDb"));

// ──────────────────────────────────────────────────────────────────────────────
// 4. DEPENDENCY INJECTION – REPOSITORIES & SERVICES
// ──────────────────────────────────────────────────────────────────────────────
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

// ──────────────────────────────────────────────────────────────────────────────
// 5. SWAGGER / OPENAPI
// ──────────────────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "User Management API", Version = "v1" });

    // Allow testers to supply the X-API-KEY header directly in Swagger UI
    c.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Name = "X-API-KEY",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Description = "Enter your API key in the field below."
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ──────────────────────────────────────────────────────────────────────────────
// 6. LOGGING (built-in; enriched by our LoggingMiddleware)
// ──────────────────────────────────────────────────────────────────────────────
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// ──────────────────────────────────────────────────────────────────────────────
// 7. MIDDLEWARE PIPELINE  (ORDER MATTERS)
// ──────────────────────────────────────────────────────────────────────────────

// 7a. Global exception handler – must be FIRST so it wraps everything.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 7b. Request logging – runs before auth so every request is logged.
app.UseMiddleware<LoggingMiddleware>();

// 7c. API key authentication – rejects unauthenticated requests early.
app.UseMiddleware<ApiKeyMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ──────────────────────────────────────────────────────────────────────────────
// 8. SEED DATA (optional – makes manual testing easier)
// ──────────────────────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

app.Run();
