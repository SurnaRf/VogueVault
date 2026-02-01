using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Common;
using Common.Services;
using VogueVault.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using Common.Entities;
using System;

/*
var hasher = new PasswordHasher<User>();
var u = new User { Id = 1, Username = "admin" };
var hash = hasher.HashPassword(u, "adminpass");
Console.WriteLine("NEW HASH: " + hash);
*/
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<BrandService>();
builder.Services.AddScoped<ClothingItemService>();
builder.Services.AddScoped<OutfitService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<CategoryItemService>();


builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    });

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = "fmi",
            ValidAudience = "front-end",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes("!Password123!Password123!Password123")
            )
        };
    });

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
