
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
//ing ScheduleAssignmentService.Models;
using ScheduleAssignmentService.Models;
using ScheduleAssignmentService.Repository;
using ScheduleAssignmentService.Services;
using System.Text;

namespace ScheduleAssignmentService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<Schedule_Assignment_Context>((options) =>
               options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );

            //builder.Services.AddCors(options => {
            //    options.AddPolicy("AllowAngular", policy => {
            //        policy.WithOrigins("http://localhost:4200") // Must match your Angular URL exactly
            //              .AllowAnyMethod() // Allows GET, POST, PUT, DELETE
            //              .AllowAnyHeader(); // Allows Authorization headers
            //    });
            //});

            builder.Services.AddCors(Options =>
            {
                Options.AddPolicy("policy", policy =>
                {
                    policy.AllowAnyHeader();
                    policy.AllowAnyMethod();
                    policy.AllowAnyOrigin();
                });
            });


            builder.Services.AddControllers();

            builder.Services.AddHttpClient("ScheduleService", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7036");
            });

            builder.Services.AddHttpClient("TechnicianService", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5063");
            });

            builder.Services.AddScoped<Repository.Schedule_Assignment_Repository>();
            builder.Services.AddScoped<Services.Schedule_Assignment_Service>();

            var jwtKey = builder.Configuration["Jwt:Key"];
            var jwtIssuer = builder.Configuration["Jwt:Issuer"];
            var jwtAudience = builder.Configuration["Jwt:Audience"];

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // 🚀 Set to false for clean property mapping
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey ?? "")),

                   
                    RoleClaimType = "role"
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"---> AUTHENTICATION FAILED: {context.Exception.Message}");
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        Console.WriteLine($"---> ON CHALLENGE: {context.Error}, {context.ErrorDescription}");
                        return Task.CompletedTask;
                    }
                };
            });

            

            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseCors("policy");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.Use(async (context, next) =>
            {
                var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                Console.WriteLine($"---> [DEBUG] Received Header: {authHeader ?? "NULL"}");
                await next();
            });


            app.MapControllers();

            app.Run();
        }
    }
}
