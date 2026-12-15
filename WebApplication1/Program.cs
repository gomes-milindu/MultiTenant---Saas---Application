using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi; 
using System.Text;
using System.Threading.RateLimiting;
using WebApplication1.BackgroundServices;
using WebApplication1.Data;
using WebApplication1.Middleware;
using WebApplication1.Repository.Auth.Impl;
using WebApplication1.Repository.Communication.Impl;
using WebApplication1.Repository.Impl;
using WebApplication1.Repository.Interface;
using WebApplication1.Security;
using WebApplication1.Service.Academic.Impl;
using WebApplication1.Service.Auth.Impl;
using WebApplication1.Service.Communication.Impl;
using WebApplication1.Service.Impl;
using WebApplication1.Service.Interface;
using WebApplication1.Service.Storage.Impl;


DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);

// 1. Connection string resolution
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("MySqlConnection")
    ?? throw new InvalidOperationException("Connection string 'MySqlConnection' was not found.");

// 2. EF Core - MySQL Configuration
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

    options.UseMySql(connectionString, serverVersion, mySqlOptions =>
    {
        mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null);
    });
});


// 3. Rate Limiter
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("LoginPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                Window = TimeSpan.FromSeconds(10),
                PermitLimit = 3,
                QueueLimit = 0,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            }));

    options.AddPolicy("ForgotPasswordPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                Window = TimeSpan.FromMinutes(1),
                PermitLimit = 4,
                QueueLimit = 0,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            }));

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// 4. Controllers & Serialization
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// 5. Authentication & Authorization

var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY")
    ?? throw new InvalidOperationException("JWT_KEY is not configured.");

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services
    .AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    status = 401,
                    title = "Unauthorized",
                    message = "Authentication token is missing, invalid, or expired."
                });
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    status = 403,
                    title = "Forbidden",
                    message = "You do not have permission to access this resource."
                });
            }
        };
    });

builder.Services.AddAuthorization();

// 6. Swagger Configuration (Swashbuckle v10+ ක්‍රමය)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token here"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database")
    .AddCheck<SupabaseHealthCheck>("supabase_storage")
    .AddCheck<EmailHealthCheck>("email_smtp")
    .AddCheck<SmsHealthCheck>("sms_gateway");

var enablePiiEncryption = builder.Configuration.GetValue<bool>("Security:EnablePiiEncryption", true);
var dataEncryptionKey = Environment.GetEnvironmentVariable("DATA_ENCRYPTION_KEY")?.Trim() ?? string.Empty;
var blindIndexKey = Environment.GetEnvironmentVariable("BLIND_INDEX_KEY")?.Trim() ?? string.Empty;

if (blindIndexKey.Length < 32)
{
    throw new InvalidOperationException(
        $"BLIND_INDEX_KEY is missing or too short (length={blindIndexKey.Length}). " +
        $"Check your .env file in D:\\Matinus Phy6\\Backend_sandaru\\WebApplication1\\.env");
}

PiiEncryptionHelper.Initialize(dataEncryptionKey, blindIndexKey, enablePiiEncryption);

// 7. Application Services & Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IInstituteRepository, InstituteRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<IEmailService, EmailSender>();
builder.Services.AddTransient<IAuthService, AuthService>();
builder.Services.AddScoped<ISmsService, SmsSender>();
builder.Services.AddTransient<IForgotPasswordRepository, ForgotPasswordRepository>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IInstituteService, InstituteService>();
builder.Services.AddScoped<IBatchService, BatchService>();
builder.Services.AddScoped<IBatchRepository, BatchRepository>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IClassFeePlanRepository, ClassFeePlanRepository>();
builder.Services.AddScoped<IClassFeePlanService, ClassFeePlanService>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IPackageRepository, PackageRepository>();
builder.Services.AddScoped<IPackageService, PackageService>();
builder.Services.AddScoped<ITeacherPackageRepository, TeacherPackageRepository>();
builder.Services.AddScoped<ITeacherPackageService, TeacherPackageService>();
builder.Services.AddScoped<ITeacherProfileRepository, TeacherProfileRepository>();
builder.Services.AddScoped<ITeacherProfileService, TeacherProfileService>();
builder.Services.AddHttpClient<IFileStorageService, SupabaseStorageService>();
/*builder.Services.AddHostedService<SystemHealthMonitorBackgroundService>();*/
builder.Services.AddScoped<IAdminMessagingRepository, AdminMessagingRepository>();
builder.Services.AddScoped<IClassInvoiceRepository, ClassInvoiceRepository>();
builder.Services.AddScoped<IClassInvoiceService, ClassInvoiceService>();

// Service registration (මේක දැනටමත් ඇති)
builder.Services.AddScoped<IAdminMessagingService, AdminMessagingService>();
builder.Services.AddHostedService<PackageExpirationBackgroundService>();
builder.Services.AddHostedService<PackageReminderBackgroundService>();

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

// 8. CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Global Exception Handling & ProblemDetails
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Optional: Validate real database connectivity at boot
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        if (await dbContext.Database.CanConnectAsync())
        {
            Console.WriteLine("Database connected successfully.");
        }
        else
        {
            Console.WriteLine("Warning: Database reachable test returned false.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database connection failed on startup: {ex.Message}");
    }
}

// HTTP Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapHealthChecks("/health").AllowAnonymous();
 


app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();