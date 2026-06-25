using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UserService.Repository;
using System.Text;
//using UserService.Data; // 🚀 Change this to your actual DbContext namespace
using UserService.Models;
 // 🚀 Change this to your Repository namespace
using UserService.Services; // 🚀 Change this to your Service namespace

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. DATABASE CONFIGURATION
// ==========================================
// Retrieves the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseSqlServer(connectionString)); // Swap to UseNpgsql or UseMySql if needed

// ==========================================
// 2. DEPENDENCY INJECTION LOGIC
// ==========================================
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserManagementService>();

// ==========================================
// 3. JWT AUTHENTICATION CONFIGURATION
// ==========================================
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"] ?? "YourSuperSecretBackUpKeyWith32Bytes!");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false, // Set to true if Issuer tracking is required
        ValidateAudience = false
    };
});

// Add framework essentials
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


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


// ... (after builder.Build())

// 2. Enable the CORS middleware


var app = builder.Build();

app.UseCors("policy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ==========================================
// 4. MIDDLEWARE EXECUTION PIPELINE
// ==========================================





app.UseAuthentication(); // 🔒 Crucial: Must be initialized first to check identity keys
app.UseAuthorization();  // 🔒 Checks if the identified user holds valid Roles (FleetManager/Technician)

app.MapControllers();


// Place this right above app.Run(); inside Program.cs
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UserDbContext>();

    // Ensure the database table exists
    context.Database.EnsureCreated();

    // Seed if empty
    if (!context.Users.Any(u => u.Role == "Manager"))
    {
        var admin = new User
        {
            Employee_Id = "M1001",
            Email_Id = "admin_fleet",
            // This is "Password123" encrypted via BCrypt
            Password = "Password123",
            Role = "Manager"
        };
        context.Users.Add(admin);
        context.SaveChanges();
        Console.WriteLine("---> Seeded default FleetManager account (admin_fleet / Password123)");
    }
}

app.Run();