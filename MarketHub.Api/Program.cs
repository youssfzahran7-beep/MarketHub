using MarketHub.Domain.Entityes;
using MarketHub.Infrastructure;
using MarketHub.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using System.Text;

using MarketHub.Application;

var builder = WebApplication.CreateBuilder(args);

// 1. Add basic API services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Register Application services (MediatR, FluentValidation, Pipeline Behaviors)
builder.Services.AddApplicationServices();

// Register GraphQL Server for optimized querying
builder.Services
    .AddGraphQLServer()
    .AddQueryType<MarketHub.Api.GraphQL.Query>()
    .AddProjections()
    .AddFiltering()
    .AddSorting();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MarketHub API", Version = "v1" });

    // Enable Authorization button in Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token directly in the text input below (Without the word 'Bearer')."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// 3. Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. Custom Infrastructure Services
builder.Services.AddInfrastructureServices(builder.Configuration);

// 5. Identity Configuration
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
})
.AddRoles<ApplicationRole>() // or IdentityRole if you didn't create a custom role class
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 6. JWT Authentication Configuration
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Secret"]!))
    };
});

// ==========================================
// BUILD THE APP
// ==========================================
var app = builder.Build();

app.UseMiddleware<MarketHub.Api.Middlewares.ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authentication MUST come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Map GraphQL Endpoint (Banana Cake Pop IDE & Single Query Endpoint)
app.MapGraphQL("/graphql");

// Seed Roles and Admin User
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    await MarketHub.Infrastructure.Data.SeedData.SeedAsync(userManager, roleManager, config);
}

app.Run();