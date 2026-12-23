using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniBank.Data;
using MiniBank.Helpers;
using MiniBank.Services;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste your JWT token ONLY."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var jwtSection = builder.Configuration.GetSection("Jwt");
var keyString = jwtSection["Key"];

if (string.IsNullOrWhiteSpace(keyString))
{
    // The key must never be stored in the repository.
    // Locally a random key is enough: tokens simply stop working after a restart.
    if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Set the JWT key in the Jwt__Key environment variable.");

    keyString = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
}

var issuer = jwtSection["Issuer"] ?? "MiniBankAPI";
var audience = jwtSection["Audience"] ?? "MiniBankClient";
var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));

builder.Services.Configure<JwtSettings>(options =>
{
    options.SecretKey = keyString;
    options.Issuer = issuer;
    options.Audience = audience;
    options.ExpiryHours = int.Parse(jwtSection["ExpiryHours"] ?? "2");
});

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<CardService>();
builder.Services.AddScoped<LoanService>();
builder.Services.AddScoped<ExchangeService>();
builder.Services.AddScoped<JwtHelper>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = securityKey,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}

// Business rule errors (BankException) become a 400 response with a clear message
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (BankException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();