
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using VehicleService.Models;
using VehicleService.Repository;
using VehicleService.Services;

namespace VehicleService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<VehicleDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<VehicleRepository>();
            builder.Services.AddScoped<VehiclesService>();

            var serviceBUrl = builder.Configuration["ServiceUrls:ServiceB"]
                  ?? "https://localhost:7152/api";
            var serviceCUrl = builder.Configuration["ServiceUrls:ServiceC"]
                              ?? "https://localhost:7036/api";

            // 2. Register ServiceB using the configuration variable
            builder.Services.AddHttpClient("ServiceB", client =>
            {
                client.BaseAddress = new Uri(serviceBUrl);
            });

            // 3. Register ServiceC using the configuration variable
            builder.Services.AddHttpClient("ServiceC", client =>
            {
                client.BaseAddress = new Uri(serviceCUrl);
            });

            //var serviceburl = builder.Configuration["ServiceUrls:ServiceB"];
            //var servicecurl = builder.Configuration["ServiceUrls:ServiceC"];

            //builder.Services.AddHttpClient("ServiceB", client =>
            //{
            //    // Make sure this port matches your MasterService launchSettings.json exactly!
            //    client.BaseAddress = new Uri("https://localhost:7152/");
            //});

            //builder.Services.AddHttpClient("ServiceC", client =>
            //{
            //    // Make sure this port matches your ScheduleService launchSettings.json exactly!
            //    client.BaseAddress = new Uri("https://localhost:7036/");
            //});

            // Configure JWT Authentication
            var jwtKey = builder.Configuration["Jwt:Key"];
            var jwtIssuer = builder.Configuration["Jwt:Issuer"];
            var jwtAudience = builder.Configuration["Jwt:Audience"];

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey ?? ""))
                    };
                });

            

            builder.Services.AddAuthorization();

            builder.Services.AddControllers();

            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowAngular",
            //        policy => policy.WithOrigins("http://localhost:4200") // Your Angular URL
            //                        .AllowAnyMethod()
            //                        .AllowAnyHeader());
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

            // Configure Swagger to support JWT
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Vehicle Service API", Version = "v1" });

                // Add JWT Authentication to Swagger
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            var app = builder.Build();

            app.UseCors("policy");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

