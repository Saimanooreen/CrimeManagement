using Microsoft.OpenApi;
using CrimeManagement.Application.Configurations;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Application.Interfaces.Services;
using CrimeManagement.Application.Services.Auth;
using CrimeManagement.Application.Services.Incident;
using CrimeManagement.Application.Services.Officer;
using CrimeManagement.API.Middleware;
using CrimeManagement.Infrastructure.Authentication;
using CrimeManagement.Infrastructure.Data;
using CrimeManagement.Infrastructure.PDF;
using CrimeManagement.Infrastructure.Repositories;
using CrimeManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<CrimeManagementDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!))
            };
    });
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();

builder.Services.AddScoped<IIncidentService, IncidentService>();
builder.Services.AddScoped<
    IOfficerAssignmentRepository,
    OfficerAssignmentRepository>();

builder.Services.AddScoped<
    IOfficerAssignmentService,
    OfficerAssignmentService>();
builder.Services.AddScoped<
    IOfficerRepository,
    OfficerRepository>();

builder.Services.AddScoped<
    IOfficerService,
    OfficerService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<
    IEmailService,
    EmailService>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection(
        "EmailSettings"));
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<CrimeManagementDbContext>();

    await SeedData.InitializeAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
}
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors("ReactPolicy");
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
