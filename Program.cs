using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MyBackend.Data;
using MyBackend.Models;
using MyBackend.Services;
using MyBackend.Validators;
using System.Security.Claims;
using System.Text;

namespace MyBackend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();



            // Swagger
            // Swagger
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT access token."
                });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] =
                            new List<string>()
                    });
            });
            // OpenAPI for Scalar
            builder.Services.AddOpenApi();

            builder.Services.AddControllers(options =>
            options.ModelValidatorProviders.Clear());

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                ));


            // FluentValidation
            builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();


            
            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection("Jwt")
            );


            builder.Services.AddSingleton<TokenService>();

            builder.Services.AddScoped<IFileService, FileService>();

            builder.Services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 15 * 1024 * 1024;
            });


            
            var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();

            builder.Services.AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme
            )
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                   
                    ValidateIssuer = true,

                    ValidateAudience = true,

                    ValidateLifetime = true,

                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettings!.Issuer,
         
                    ValidAudience = jwtSettings.Audience,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Key)
                    ),

                    RoleClaimType = ClaimTypes.Role,

                    NameClaimType = ClaimTypes.Name
                };
            });


            
            builder.Services.AddAuthorization();


           
            // Build Application
            var app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                // Swagger
                app.UseSwagger();
                app.UseSwaggerUI();

                // Scalar
                // app.MapScalarApiReference();
                // app.MapOpenApi();
            }


            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}