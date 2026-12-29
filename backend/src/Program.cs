using backend.Data;
using backend.Services;
using backend.Interfaces;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Contracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors.Select(error =>
                    string.IsNullOrWhiteSpace(error.ErrorMessage) ? "Valor inválido." : error.ErrorMessage).ToArray());

        return new BadRequestObjectResult(new ApiResponse<object>(
            "A requisição contém dados inválidos.", Errors: errors));
    };
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("CodespacesDev", policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoriesService, CategoriesService>();
builder.Services.AddScoped<IFinancialAccountService, FinancialAccountService>();
builder.Services.AddScoped<ITransactionsService, TransactionsService>();
builder.Services.AddScoped<ITransfersService, TransfersService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
       IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
   };
   options.MapInboundClaims = false;
   options.Events = new JwtBearerEvents
   {
       OnChallenge = async context =>
       {
           context.HandleResponse();
           context.Response.StatusCode = StatusCodes.Status401Unauthorized;
           context.Response.ContentType = "application/json";
           await context.Response.WriteAsJsonAsync(
               new ApiResponse<object>("Autenticação necessária ou token inválido."),
               context.HttpContext.RequestAborted);
       },
       OnTokenValidated = async context =>
       {
           var jti = context.Principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

           if (string.IsNullOrWhiteSpace(jti))
           {
               context.Fail("O token não contém um identificador.");
               return;
           }

           var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();

           var isRevoked = await db.RevokedTokens.AnyAsync(
            token => token.Jti == jti,
            context.HttpContext.RequestAborted
           );

           if(isRevoked)
           {
               context.Fail("O token foi revogado.");
           }
       }
   };
});
builder.Services.AddAuthorization();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseCors("CodespacesDev");
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
