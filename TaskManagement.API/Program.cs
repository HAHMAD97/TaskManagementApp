using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Repositories;
var builder = WebApplication.CreateBuilder(args); 
// Add services to the container 
builder.Services.AddControllers(); 
builder.Services.AddOpenApi();

// Configure SQLite Database 
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))); 


// Register Repository 
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
// Configure JWT Authentication 
var jwtSettings = builder.Configuration.GetSection("JwtSettings"); var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured"); builder.Services.AddAuthentication(options => { options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; }).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero // Optional: removes default 5 min tolerance 
    };
});
builder.Services.AddAuthorization();
var app = builder.Build(); 
// Configure the HTTP request pipeline 
 if (app.Environment.IsDevelopment()) 
 { 
    // app.UseSwagger();
    // app.UseSwaggerUI();
    app.MapOpenApi();
 } 
// IMPORTANT: Authentication must come before Authorization 
app.UseAuthentication(); 
app.UseAuthorization(); 
app.MapControllers(); 
app.Run();