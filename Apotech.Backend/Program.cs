using System.Text;
using Apotech.Backend.Models;
using Apotech.Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Resolve sensitive configurations from Environment Variables with fallback to appsettings / dev defaults
var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=apotek_sample;Username=postgres;Password=Anse1@vry1y";

var jwtKey = Environment.GetEnvironmentVariable("JWT_SECRET")
    ?? Environment.GetEnvironmentVariable("JWT_KEY")
    ?? builder.Configuration["Jwt:Key"]
    ?? "your_super_secret_key_which_is_at_least_32_bytes_long";

// Sync resolved values back to builder.Configuration for consistency across all services
builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString;
builder.Configuration["Jwt:Key"] = jwtKey;

// Register Health Checks with PostgreSQL connectivity probe
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString, name: "postgresql", tags: new[] { "db", "ready" });

// Add DbContext — register custom PostgreSQL enums at DataSource level
// Required by Npgsql: custom enum types must be mapped on the connection/data source,
// not just in OnModelCreating, otherwise SaveChangesAsync throws on enum serialization.
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.MapEnum<UnitType>("UnitType");
dataSourceBuilder.MapEnum<InspectionGeneralLevel>("InspectionGeneralLevel");
dataSourceBuilder.MapEnum<ContainerType>("ContainerType");
var dataSource = dataSourceBuilder.Build();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(dataSource));

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNextJs", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Add Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

builder.Services.AddAuthorization();

// Add Controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register Services
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<INtpService, NtpService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IVerificationService, VerificationService>();
builder.Services.AddScoped<IAnsiService, AnsiService>();
builder.Services.AddScoped<IHistoryService, HistoryService>();

// Register Background Hosted Services for GAMP 5 Continuous Monitoring
builder.Services.AddHostedService<NtpMonitoringHostedService>();

var app = builder.Build();

// Seed / update default user adminQA@dankos.com
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Automatically apply EF Core migrations on application startup
        db.Database.Migrate();

        var adminUser = db.Users.FirstOrDefault(u => u.Email == "adminQA@dankos.com" || u.Email == "admin@dankos.com");
        if (adminUser == null)
        {
            var adminRole = db.Roles.FirstOrDefault(r => r.Name == "ADMIN");
            if (adminRole == null)
            {
                adminRole = new Role
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = "ADMIN",
                    Description = "Administrator Role",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                db.Roles.Add(adminRole);
            }

            adminUser = new User
            {
                Id = Guid.NewGuid().ToString("N"),
                Email = "adminQA@dankos.com",
                Name = "QA Administrator",
                Password = BCrypt.Net.BCrypt.HashPassword("Dankos2026"),
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            db.Users.Add(adminUser);

            db.UserRoles.Add(new UserRole
            {
                Id = Guid.NewGuid().ToString("N"),
                UserId = adminUser.Id,
                RoleId = adminRole.Id,
                CreatedAt = DateTime.Now
            });

            db.SaveChanges();
            Console.WriteLine("[SEED] Default admin user adminQA@dankos.com successfully seeded.");
        }
        else
        {
            adminUser.Email = "adminQA@dankos.com";
            adminUser.Password = BCrypt.Net.BCrypt.HashPassword("Dankos2026");
            adminUser.UpdatedAt = DateTime.Now;
            db.SaveChanges();
            Console.WriteLine("[SEED] Default admin user updated to adminQA@dankos.com with new password.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[SEED ERROR] Failed to seed admin user: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowNextJs");

app.UseAuthentication();
app.UseAuthorization();

// Public Health Check endpoint verifying PostgreSQL connectivity
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            status = report.Status.ToString(),
            timestamp = DateTime.UtcNow,
            durationMs = report.TotalDuration.TotalMilliseconds,
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                durationMs = e.Value.Duration.TotalMilliseconds,
                error = e.Value.Exception?.Message
            })
        };
        await context.Response.WriteAsJsonAsync(response);
    }
}).AllowAnonymous();

app.MapControllers();

app.Run();
