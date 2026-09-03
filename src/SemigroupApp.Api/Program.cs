using Applicaion.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resend;
using SemigroupApp.Api.Exceptions;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Infrastructure.Authentication;
using SemigroupApp.Infrastructure.Data;
using SemigroupApp.Infrastructure.Extensions;
using SemigroupApp.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();

builder.Services.AddOpenApi();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(IAssamplyMarker).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(IAssamplyMarker).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddDbContext<ApplicationDbContext>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHealthChecks();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IPasswordResetTokenRepository,PasswordResetTokenRepository>();
builder.Services.AddOptions();
builder.Services.AddHttpClient<ResendClient>();
builder.Services.Configure<ResendClientOptions>(
    builder.Configuration.GetSection("Resend"));
builder.Services.AddScoped<IResend, ResendClient>();
builder.Services.AddScoped<IEmailService, ResendEmailService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ICalculationRepository, CalculationRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCorsPolicy();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSwagger();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{ 
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>(); await AdminSeeder.SeedAsync(
    dbContext,
    passwordHasher,
    builder.Configuration);
}


    app.UseSwagger();
    app.MapSwaggerUI();

app.UseExceptionHandler();

app.UseHttpsRedirection();
app.UseCors("SemigroupAppPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();