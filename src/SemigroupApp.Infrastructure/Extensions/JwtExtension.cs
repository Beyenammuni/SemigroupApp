using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text;

namespace SemigroupApp.Infrastructure.Extensions
{
    public static class JwtExtension
    {
        public static void AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddAuthentication(
                    JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    var jwtSection = configuration.GetSection("Jwt");

                    var key = jwtSection["Key"]
                        ?? throw new InvalidOperationException(
                            "JWT anahtarı eksik.");

                    var issuer = jwtSection["Issuer"];
                    var audience = jwtSection["Audience"];

                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuerSigningKey = true,

                            IssuerSigningKey =
                                new SymmetricSecurityKey(
                                    Encoding.UTF8.GetBytes(key)),

                            ValidateIssuer = true,
                            ValidIssuer = issuer,

                            ValidateAudience = true,
                            ValidAudience = audience,

                            ValidateLifetime = true,

                            ClockSkew = TimeSpan.Zero
                        };

                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();

                            context.Response.StatusCode =
                                StatusCodes.Status401Unauthorized;

                            context.Response.ContentType =
                                "application/json";

                            await context.Response.WriteAsJsonAsync(
                                new ProblemDetails
                                {
                                    Status =
                                        StatusCodes.Status401Unauthorized,

                                    Title = "Unauthorized",

                                    Detail =
                                        "Kimlik doğrulama gereklidir."
                                });
                        },

                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode =
                                StatusCodes.Status403Forbidden;

                            context.Response.ContentType =
                                "application/json";

                            await context.Response.WriteAsJsonAsync(
                                new ProblemDetails
                                {
                                    Status =
                                        StatusCodes.Status403Forbidden,

                                    Title = "Forbidden",

                                    Detail =
                                        "Bu kaynağa erişim izniniz yok."
                                });
                        }
                    };
                });
        }
    }
}