using System.Text;
using System.Text.Json.Serialization;
using BankingApp.Api.Data;
using BankingApp.Api.Middleware;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

// Controllers. Enums are sent as text in JSON ("Approved" instead of 2).
// Invalid requests (e.g. a missing field) return { "message": "..." }, the same shape
// as every other error, so the React app only has to handle one format.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = context =>
        {
            var firstError = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrEmpty(m)) ?? "The request is not valid.";
            return new BadRequestObjectResult(new { message = firstError });
        });

// Database (SQL Server). The connection string is in appsettings.Development.json
// locally and in App Service settings on Azure.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Our services (business logic). One instance per HTTP request.
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<ApplicationService>();
builder.Services.AddScoped<KycService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TicketService>();

// AI assistant. It calls Azure OpenAI over HTTP; give up if no answer after 60 seconds.
builder.Services.AddHttpClient<AiService>(client => client.Timeout = TimeSpan.FromSeconds(60));

// Blob Storage client for KYC files. One shared instance is enough (it is thread-safe).
builder.Services.AddSingleton<BlobService>();

// JWT login: every request with "Authorization: Bearer <token>" is checked here.
// The secret key comes from user-secrets locally / App Service settings on Azure.
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing. Set it with: dotnet user-secrets set \"Jwt:Key\" \"<long random text>\"");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

// Swagger: interactive API documentation at /swagger, with an "Authorize" button for the token.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var bearer = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the token from /api/auth/login",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", bearer);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { { bearer, Array.Empty<string>() } });
});

// CORS: only our React app is allowed to call this API from the browser.
const string FrontendCorsPolicy = "Frontend";
var frontendUrl = builder.Configuration["FrontendUrl"] ?? "http://localhost:5173";
builder.Services.AddCors(options =>
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins(frontendUrl)
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

// ---------- Start-up data ----------

await DbSeeder.SeedAdminAsync(app.Services, app.Configuration, app.Logger);

// ---------- Request pipeline ----------

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(FrontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Lets the test project start the API in memory.
public partial class Program { }
