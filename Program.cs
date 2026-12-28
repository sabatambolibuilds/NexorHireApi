
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NexorHire.Data;
using NexorHire.Enums;
using NexorHire.Helpers;
using NexorHire.Interfaces;
using NexorHire.Middleware;
using NexorHire.Models.Common;
using NexorHire.Repositories.Implementations;
using NexorHire.Repositories.Interfaces;
using NexorHire.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controllers and OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

// Database
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "ConnectionStrings:DefaultConnection is missing.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddMemoryCache();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// JWT Configuration
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
{
    throw new InvalidOperationException(
        "JWT key must contain at least 32 characters.");
}

if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT issuer and audience must be configured.");
}

// Authentication and Auth Module DI
builder.Services.AddScoped<
    IPasswordHasher<ApplicationUser>,
    PasswordHasher<ApplicationUser>>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IOTPService, OTPService>();
builder.Services.AddSingleton<JwtHelper>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Recruitment Module DI
builder.Services.AddScoped<IInterviewService, InterviewService>();
builder.Services.AddScoped<IJobSearchService, JobSearchService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// Employer Module DI
builder.Services.AddScoped<IEmployerRepository, EmployerRepository>();
builder.Services.AddScoped<IEmployerService, EmployerService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IPaymentServices, PaymentServices>();

// JWT Authentication
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
    });

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        nameof(UserRole.Candidate),
        policy => policy.RequireRole(nameof(UserRole.Candidate)));

    options.AddPolicy(
        nameof(UserRole.Employer),
        policy => policy.RequireRole(nameof(UserRole.Employer)));

    options.AddPolicy(
        nameof(UserRole.Admin),
        policy => policy.RequireRole(nameof(UserRole.Admin)));
});

// Swagger
builder.Services.AddSwaggerGen(options =>
{
    var xmlDocumentationFile = Path.Combine(
        AppContext.BaseDirectory,
        $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml");

    if (File.Exists(xmlDocumentationFile))
    {
        options.IncludeXmlComments(
            xmlDocumentationFile,
            includeControllerXmlComments: true);
    }

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NexorHire API",
        Version = "v1",
        Description =
            "Authentication, Candidate, Employer, Recruitment and Admin APIs."
    });

    options.TagActionsBy(apiDescription =>
    [
        apiDescription.GroupName
            ?? apiDescription.ActionDescriptor.RouteValues["controller"]
            ?? "API"
    ]);

    options.DocInclusionPredicate((_, apiDescription) =>
    {
        var path = apiDescription.RelativePath?.Trim('/');

        var isCandidateListing =
            string.Equals(
                apiDescription.HttpMethod,
                "GET",
                StringComparison.OrdinalIgnoreCase)
            &&
            (string.Equals(
                path,
                "api/Candidate",
                StringComparison.OrdinalIgnoreCase)
             ||
             string.Equals(
                path,
                "api/Candidate/{id}",
                StringComparison.OrdinalIgnoreCase));

        return !isCandidateListing;
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter a valid JWT access token as: Bearer {token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "NexorHire API v1");

        options.RoutePrefix = "swagger";
    });

    app.MapOpenApi();
}

// Middleware Pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// Seed default subscription plans
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DbInitializer.InitializeAsync(dbContext);
}

app.Run();
