using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ScheduleService.BackgroundService;
using ScheduleService.Models;
using System.Text;

namespace ScheduleService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowAngular",
            //        policy => policy.WithOrigins("http://localhost:4200") // Your Angular URL
            //                        .AllowAnyMethod()                     // Allows GET, PUT, POST, DELETE
            //                        .AllowAnyHeader());                   // Allows Authorization headers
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

            builder.Services.AddDbContext<ScheduleContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Business Logic Repositories and Services
            builder.Services.AddScoped<ScheduleService.Repository.ServiceScheduleRepository>();
            builder.Services.AddScoped<ScheduleService.Services.ServiceScheduleService>();
            builder.Services.AddHttpClient<ScheduleService.Clients.ExternalServiceClient>();

            // 🚀 Tell the engine to execute our continuous monitoring worker loop
            builder.Services.AddHostedService<ScheduleMonitoringWorker>();

            // Configure HTTP clients for downstream microservices
            builder.Services.AddHttpClient("ServiceB", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5043"); // Added api/ segment 🚀
            });

            // 🚀 1. REGISTER JWT BEARER AUTHENTICATION SCHEMES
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

                    // 🚀 ADD THIS STRING MAPPING LINE TO RECOGNIZE ROLES:
                    RoleClaimType = "role"
                };



                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"---> JWT AUTH FAILED: {context.Exception.Message}");
                        return Task.CompletedTask;
                    }
                };
            });




            

            builder.Services.AddAuthorization();

            // Configure Swagger/OpenAPI (Duplicates removed)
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

            // 🚀 2. VERIFY THE EXACT MIDDLEWARE SECURITY ORDER
            app.UseRouting();

            app.UseAuthentication(); // ⬅️ Validates the token sent by VehicleService
            app.UseAuthorization();  // ⬅️ Verifies the "FleetManager" role constraint

            app.MapControllers();

            app.Run();
        }
    }
}