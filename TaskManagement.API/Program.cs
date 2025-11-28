using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
var builder = WebApplication.CreateBuilder(args); 
// Add services to the container 
builder.Services.AddControllers(); 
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
}); builder.Services.AddAuthorization(); var app = builder.Build(); 
// Configure the HTTP request pipeline 
 if (app.Environment.IsDevelopment()) 
 { 
    //app.UseSwagger(); 
    //app.UseSwaggerUI(); 
 } 
// IMPORTANT: Authentication must come before Authorization 
app.UseAuthentication(); 
app.UseAuthorization(); 
app.MapControllers(); 
app.Run();