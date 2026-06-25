
using Microsoft.EntityFrameworkCore;
using ServiceHistoryService.Models;
using System.Text;
using Microsoft.IdentityModel.Tokens;

using Microsoft.AspNetCore.Authentication.JwtBearer;
namespace ServiceHistoryService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ServiceHistoryContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowAll",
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


            builder.Services.AddControllers();

                builder.Services.AddScoped<ServiceHistoryService.Service.ServiceHistoryServices>();
                builder.Services.AddScoped<ServiceHistoryService.Repository.ServiceHistoryRepository>();
                builder.Services.AddHttpClient("ServiceAssignmentService", client =>
                {
                    client.BaseAddress = new Uri("https://localhost:7062");
                });

                builder.Services.AddHttpClient("ServiceSchedule", client =>
                {
                    client.BaseAddress = new Uri("https://localhost:7036");
                });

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
                   });
                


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


                app.MapControllers();

                app.Run();
            
        }
    }
}
